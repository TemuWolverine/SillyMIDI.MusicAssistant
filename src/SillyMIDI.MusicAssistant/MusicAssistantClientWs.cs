using System.Buffers;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SillyMIDI.MusicAssistant.Converters;
using SillyMIDI.MusicAssistant.Events;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Hardened native <see cref="ClientWebSocket"/> transport client for Music Assistant.
/// Supports direct UTF-8 single-pass frame routing, chunked (<c>partial: true</c>) responses,
/// structured error frames, timeouts, cancellation, isolated credential login, automatic
/// reconnect with re-authentication, bounded shutdown, and trim/AOT-safe serialization.
/// </summary>
public partial class MusicAssistantClientWs : IMusicAssistantClientWs
{
    private const int DefaultReceiveBufferSize = 16 * 1024;
    private const int MaxRetainedBufferCapacity = 256 * 1024;
    private const int MaxIncomingMessageBytes = 32 * 1024 * 1024;
    private static readonly TimeSpan MaxReconnectDelay = TimeSpan.FromSeconds(15);

    private enum FrameReadResult
    {
        Closed,
        Text,
        Binary
    }

    private static readonly byte[] PartialPrefixStart = "{\"message_id\":"u8.ToArray();
    private static readonly byte[] PartialPrefixEnd = ",\"partial\":false,\"result\":["u8.ToArray();
    private static readonly byte[] PartialSuffix = "]}"u8.ToArray();

    private delegate void Utf8Callback(ReadOnlySpan<byte> utf8Json);

    private sealed class PendingRequest
    {
        public string Command { get; }
        public Utf8Callback OnComplete { get; }
        public Action<Exception> OnError { get; }
        public ArrayBufferWriter<byte>? PartialBuffer { get; set; }
        public bool HasPartialElements { get; set; }

        public PendingRequest(string command, Utf8Callback onComplete, Action<Exception> onError)
        {
            Command = command;
            OnComplete = onComplete;
            OnError = onError;
        }
    }

    private readonly MusicAssistantClient _parent;
    private readonly MusicAssistantClientOptions _options;
    private readonly ILogger _logger;
    private readonly SemaphoreSlim _connectSemaphore = new(1, 1);
    private readonly SemaphoreSlim _sendSemaphore = new(1, 1);
    private readonly ConcurrentDictionary<string, PendingRequest> _pending = new(StringComparer.Ordinal);
    private readonly EventBroadcaster<BaseEventResponse> _events = new();
    private readonly ConcurrentQueue<Action> _lifecycleQueue = new();
    private int _lifecycleDrainRunning;

    private ClientWebSocket? _socket;
    private CancellationTokenSource? _receiveLoopCts;
    private Task? _receiveLoopTask;
    private string _baseUrl;
    private string _token = string.Empty;
    private volatile bool _isAuthenticated;
    private volatile bool _userDisconnected;
    private int _disposed;

    // Test hook allowing deterministic unit testing without a live WebSocket server.
    internal Action<string>? FrameSenderOverride { get; set; }

    /// <inheritdoc />
    public IObservable<BaseEventResponse> Events => _events;

    /// <inheritdoc />
    public ServerInfo? ServerInfo { get; private set; }

    /// <inheritdoc />
    public bool IsConnected => FrameSenderOverride is not null || (_socket is { State: WebSocketState.Open });

    /// <inheritdoc />
    public bool IsAuthenticated => _isAuthenticated;

    /// <inheritdoc />
    public event Action? Connected;

    /// <inheritdoc />
    public event Action<Exception?>? Disconnected;

    /// <inheritdoc />
    public event Action? Reconnecting;

    /// <inheritdoc />
    public event Action? Reconnected;

    /// <inheritdoc />
    public event Action<Exception?>? AuthenticationFailed;

    public MusicAssistantClientWs(
        MusicAssistantClient parentClient,
        string baseUrl,
        MusicAssistantClientOptions? options = null,
        ILogger? logger = null)
    {
        _parent = parentClient;
        _baseUrl = baseUrl;
        _options = options ?? parentClient.Options;
        _logger = logger ?? NullLogger.Instance;
    }

    internal void SetUrl(string url) => _baseUrl = url;

    internal void SetToken(string token) => _token = token ?? string.Empty;

    /// <inheritdoc />
    public async Task<bool> ConnectAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        await _connectSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        var authenticated = false;
        try
        {
            if (Volatile.Read(ref _disposed) != 0)
                return false;

            if (IsConnected && _isAuthenticated)
                return true;

            if (string.IsNullOrWhiteSpace(_baseUrl))
            {
                _baseUrl = _parent.GetWebSocketUrl();
            }

            await TearDownSocketAsync().ConfigureAwait(false);
            _userDisconnected = false;
            _isAuthenticated = false;
            ServerInfo = null;

            var token = GetEffectiveToken();
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("No authentication token configured for WebSocket connection.");
                return false;
            }

            using var connectTimeoutCts = CreateLinkedTimeoutCts(_options.ConnectTimeout, cancellationToken);
            var connectToken = connectTimeoutCts?.Token ?? cancellationToken;
            var socket = await OpenSocketAsync(connectToken).ConfigureAwait(false);
            if (Volatile.Read(ref _disposed) != 0)
            {
                socket.Dispose();
                return false;
            }

            var loopCts = new CancellationTokenSource();
            Volatile.Write(ref _socket, socket);
            Volatile.Write(ref _receiveLoopCts, loopCts);
            Volatile.Write(ref _receiveLoopTask, Task.Run(() => RunReceiveAndReconnectLoopAsync(socket, loopCts.Token)));

            // Re-check after publishing so Dispose() and ConnectAsync() cannot both miss each other.
            if (Volatile.Read(ref _disposed) != 0)
            {
                await TearDownSocketAsync().ConfigureAwait(false);
                return false;
            }

            authenticated = await AuthenticateAsync(token, connectToken).ConfigureAwait(false);
            if (!authenticated || Volatile.Read(ref _disposed) != 0)
            {
                authenticated = false;
                await TearDownSocketAsync().ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("WebSocket connection or authentication timed out/cancelled.");
            await TearDownSocketAsync().ConfigureAwait(false);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket connection failed.");
            await TearDownSocketAsync().ConfigureAwait(false);
            return false;
        }
        finally
        {
            SafeRelease(_connectSemaphore);
        }

        if (authenticated)
        {
            SafeInvoke(() => Connected?.Invoke());
        }

        return authenticated;
    }

    private async Task<ClientWebSocket> OpenSocketAsync(CancellationToken cancellationToken)
    {
        var socket = new ClientWebSocket();
        if (_options.KeepAliveInterval > TimeSpan.Zero)
        {
            socket.Options.KeepAliveInterval = _options.KeepAliveInterval;
        }

        try
        {
            await socket.ConnectAsync(new Uri(_baseUrl), cancellationToken).ConfigureAwait(false);
            return socket;
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task DisconnectAsync()
    {
        try
        {
            await _connectSemaphore.WaitAsync().ConfigureAwait(false);
        }
        catch (ObjectDisposedException)
        {
            return;
        }

        try
        {
            _userDisconnected = true;
            _isAuthenticated = false;
            FailAllPending(new OperationCanceledException("WebSocket client disconnected."));
            await TearDownSocketAsync().ConfigureAwait(false);
        }
        finally
        {
            SafeRelease(_connectSemaphore);
        }
    }

    /// <summary>
    /// Dispatches lifecycle callbacks off the receive/reconnect loop thread so re-entrant
    /// DisconnectAsync/DisposeAsync calls or slow handlers cannot deadlock or stall frame reads.
    /// </summary>
    private void DispatchLifecycleEvent(Action callback)
    {
        _lifecycleQueue.Enqueue(callback);
        if (Interlocked.CompareExchange(ref _lifecycleDrainRunning, 1, 0) == 0)
        {
            _ = Task.Run(DrainLifecycleQueue);
        }
    }

    private void DrainLifecycleQueue()
    {
        while (true)
        {
            while (_lifecycleQueue.TryDequeue(out var callback))
            {
                SafeInvoke(callback);
            }

            Volatile.Write(ref _lifecycleDrainRunning, 0);
            if (_lifecycleQueue.IsEmpty || Interlocked.CompareExchange(ref _lifecycleDrainRunning, 1, 0) != 0)
            {
                return;
            }
        }
    }

    private void SafeInvoke(Action callback)
    {
        try
        {
            callback();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in WebSocket lifecycle event handler.");
        }
    }

    private static void SafeRelease(SemaphoreSlim semaphore)
    {
        try
        {
            semaphore.Release();
        }
        catch (ObjectDisposedException)
        {
            // Ignore release races during disposal.
        }
    }

    private static CancellationTokenSource? CreateLinkedTimeoutCts(TimeSpan timeout, CancellationToken cancellationToken)
    {
        var hasTimeout = timeout > TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan;
        if (!cancellationToken.CanBeCanceled)
        {
            return hasTimeout ? new CancellationTokenSource(timeout) : null;
        }

        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (hasTimeout)
        {
            cts.CancelAfter(timeout);
        }
        return cts;
    }

    private void FailAllPending(Exception exception)
    {
        foreach (var kv in _pending)
        {
            if (_pending.TryRemove(kv.Key, out var pending))
            {
                pending.OnError(exception);
            }
        }
    }

    private string GetEffectiveToken() => !string.IsNullOrEmpty(_token) ? _token : (_parent.GetToken() ?? string.Empty);

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        _userDisconnected = true;
        _isAuthenticated = false;
        FailAllPending(new ObjectDisposedException(nameof(MusicAssistantClientWs)));

        var loopCts = Interlocked.Exchange(ref _receiveLoopCts, null);
        try { loopCts?.Cancel(); } catch { }

        var socket = Interlocked.Exchange(ref _socket, null);
        try { socket?.Abort(); } catch { }
        socket?.Dispose();

        var loopTask = Interlocked.Exchange(ref _receiveLoopTask, null);
        if (loopTask is not null)
        {
            // Dispose loop CTS only after the receive loop exits, without blocking the caller thread.
            // _connectSemaphore and _sendSemaphore never touch AvailableWaitHandle, so leaving them
            // undisposed avoids ObjectDisposedException if ConnectAsync/SendRawAsync is still unwinding.
            _ = loopTask.ContinueWith(
                static (_, state) => ((CancellationTokenSource?)state)?.Dispose(),
                loopCts,
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }
        else
        {
            loopCts?.Dispose();
        }

        _events.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        await DisconnectAsync().ConfigureAwait(false);
        _events.Dispose();
        GC.SuppressFinalize(this);
    }
}
