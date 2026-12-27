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
public class MusicAssistantClientWs : IMusicAssistantClientWs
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

    private async Task TearDownSocketAsync()
    {
        var loopCts = Interlocked.Exchange(ref _receiveLoopCts, null);
        var loopTask = Interlocked.Exchange(ref _receiveLoopTask, null);
        var socket = Interlocked.Exchange(ref _socket, null);

        if (loopCts is not null)
        {
            try
            {
                await loopCts.CancelAsync().ConfigureAwait(false);
            }
            catch
            {
                // Best-effort cancellation.
            }
        }

        if (socket is not null)
        {
            await CloseSocketBoundedAsync(socket, "Shutdown", _options.ShutdownTimeout).ConfigureAwait(false);
        }

        if (loopTask is not null)
        {
            try
            {
                var waitTimeout = _options.ShutdownTimeout > TimeSpan.Zero
                    ? _options.ShutdownTimeout
                    : TimeSpan.FromMilliseconds(500);
                await loopTask.WaitAsync(waitTimeout).ConfigureAwait(false);
            }
            catch
            {
                // Best-effort drain of receive loop.
            }
        }

        socket?.Dispose();
        loopCts?.Dispose();
    }

    private async Task CloseSocketBoundedAsync(ClientWebSocket socket, string description, TimeSpan timeout)
    {
        try
        {
            if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
            {
                if (timeout > TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan)
                {
                    using var closeCts = new CancellationTokenSource(timeout);
                    await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, description, closeCts.Token).ConfigureAwait(false);
                }
                else
                {
                    await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, description, CancellationToken.None).ConfigureAwait(false);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "WebSocket close handshake did not complete cleanly; aborting socket.");
            try
            {
                socket.Abort();
            }
            catch
            {
                // Ignore abort errors.
            }
        }
    }

    private async Task RunReceiveAndReconnectLoopAsync(ClientWebSocket initialSocket, CancellationToken loopCt)
    {
        var currentSocket = initialSocket;
        var buffer = new ArrayBufferWriter<byte>(DefaultReceiveBufferSize);
        var initialDelay = _options.ReconnectDelay > TimeSpan.Zero
            ? _options.ReconnectDelay
            : TimeSpan.FromSeconds(2);
        var reconnectDelay = initialDelay;

        while (!loopCt.IsCancellationRequested && Volatile.Read(ref _disposed) == 0 && !_userDisconnected)
        {
            Exception? disconnectException = null;
            try
            {
                while (!loopCt.IsCancellationRequested && currentSocket.State == WebSocketState.Open)
                {
                    buffer.Clear();
                    var frame = await ReceiveMessageAsync(currentSocket, buffer, loopCt).ConfigureAwait(false);
                    if (frame == FrameReadResult.Closed)
                    {
                        break;
                    }

                    if (frame == FrameReadResult.Binary)
                    {
                        continue;
                    }

                    if (buffer.WrittenCount > 0)
                    {
                        ProcessIncomingMessage(buffer.WrittenSpan);
                    }

                    if (buffer.Capacity > MaxRetainedBufferCapacity)
                    {
                        buffer = new ArrayBufferWriter<byte>(DefaultReceiveBufferSize);
                    }
                }
            }
            catch (OperationCanceledException) when (loopCt.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                disconnectException = ex;
                _logger.LogDebug(ex, "WebSocket receive loop interrupted.");
            }

            if (loopCt.IsCancellationRequested || Volatile.Read(ref _disposed) != 0 || _userDisconnected)
            {
                break;
            }

            _isAuthenticated = false;
            FailAllPending(disconnectException ?? new IOException("WebSocket connection lost."));

            var oldSocket = Interlocked.Exchange(ref _socket, null);
            if (oldSocket is not null && !ReferenceEquals(oldSocket, currentSocket))
            {
                oldSocket.Dispose();
            }
            currentSocket.Dispose();

            DispatchLifecycleEvent(() => Disconnected?.Invoke(disconnectException));

            if (!_options.EnableAutoReconnect)
            {
                break;
            }

            DispatchLifecycleEvent(() => Reconnecting?.Invoke());

            var reconnectedSocket = await TryReconnectAndAuthenticateAsync(initialDelay, reconnectDelay, buffer, loopCt).ConfigureAwait(false);
            if (reconnectedSocket is null)
            {
                break;
            }

            var published = false;
            try
            {
                await _connectSemaphore.WaitAsync(loopCt).ConfigureAwait(false);
                try
                {
                    if (!loopCt.IsCancellationRequested && Volatile.Read(ref _disposed) == 0 && !_userDisconnected)
                    {
                        currentSocket = reconnectedSocket;
                        _isAuthenticated = true;
                        Interlocked.Exchange(ref _socket, reconnectedSocket);
                        published = true;
                    }
                }
                finally
                {
                    SafeRelease(_connectSemaphore);
                }
            }
            catch (Exception) when (loopCt.IsCancellationRequested || Volatile.Read(ref _disposed) != 0)
            {
                published = false;
            }

            if (!published)
            {
                reconnectedSocket.Dispose();
                break;
            }

            reconnectDelay = initialDelay;
            DispatchLifecycleEvent(() => Reconnected?.Invoke());
        }
    }

    private async Task<ClientWebSocket?> TryReconnectAndAuthenticateAsync(
        TimeSpan initialDelay,
        TimeSpan currentDelay,
        ArrayBufferWriter<byte> buffer,
        CancellationToken loopCt)
    {
        var delay = currentDelay;
        while (!loopCt.IsCancellationRequested && Volatile.Read(ref _disposed) == 0 && !_userDisconnected)
        {
            var jitterFactor = 0.8 + (Random.Shared.NextDouble() * 0.4);
            var waitDelay = TimeSpan.FromMilliseconds(Math.Max(250, delay.TotalMilliseconds * jitterFactor));
            try
            {
                await Task.Delay(waitDelay, loopCt).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return null;
            }

            ClientWebSocket? socket = null;
            try
            {
                using var connectTimeoutCts = CreateLinkedTimeoutCts(_options.ConnectTimeout, loopCt);
                var connectToken = connectTimeoutCts?.Token ?? loopCt;
                socket = await OpenSocketAsync(connectToken).ConfigureAwait(false);

                var token = GetEffectiveToken();
                if (!string.IsNullOrEmpty(token))
                {
                    var authenticated = await AuthenticateDirectOnSocketAsync(socket, token, buffer, connectToken).ConfigureAwait(false);
                    if (!authenticated)
                    {
                        var authEx = new InvalidOperationException("WebSocket re-authentication rejected by server.");
                        _logger.LogWarning("{Message}", authEx.Message);
                        socket.Dispose();
                        socket = null;
                        DispatchLifecycleEvent(() => AuthenticationFailed?.Invoke(authEx));
                        delay = NextBackoffDelay(delay);
                        continue;
                    }
                }

                _logger.LogInformation("WebSocket reconnected and authenticated.");
                return socket;
            }
            catch (OperationCanceledException) when (loopCt.IsCancellationRequested)
            {
                socket?.Dispose();
                return null;
            }
            catch (Exception ex)
            {
                socket?.Dispose();
                _logger.LogDebug(ex, "WebSocket reconnect/auth attempt failed; retrying in {Delay}.", delay);
                delay = NextBackoffDelay(delay);
            }
        }

        return null;
    }

    private static TimeSpan NextBackoffDelay(TimeSpan current)
        => TimeSpan.FromMilliseconds(Math.Min(current.TotalMilliseconds * 2, MaxReconnectDelay.TotalMilliseconds));

    private async Task<bool> AuthenticateDirectOnSocketAsync(
        ClientWebSocket socket,
        string token,
        ArrayBufferWriter<byte> buffer,
        CancellationToken cancellationToken)
    {
        var auth = new Auth
        {
            MessageId = $"auth-{Guid.NewGuid():N}"
        };
        auth.SetArg("token", token, MusicAssistantJsonContext.Default.String);

        await socket.SendAsync(auth.ToUtf8Bytes(), WebSocketMessageType.Text, endOfMessage: true, cancellationToken).ConfigureAwait(false);

        while (!cancellationToken.IsCancellationRequested)
        {
            buffer.Clear();
            var frame = await ReceiveMessageAsync(socket, buffer, cancellationToken).ConfigureAwait(false);
            if (frame == FrameReadResult.Closed)
            {
                return false;
            }

            if (frame == FrameReadResult.Binary || buffer.WrittenCount == 0)
            {
                continue;
            }

            var span = buffer.WrittenSpan;
            var envelope = ScanEnvelope(span);
            if (!envelope.IsObject)
            {
                continue;
            }

            if (envelope.MessageId is null && envelope.HasServerId)
            {
                try
                {
                    ServerInfo = JsonSerializer.Deserialize(span, MusicAssistantJsonContext.Default.ServerInfo);
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize ServerInfo greeting during reconnect.");
                }
                continue;
            }

            if (string.Equals(envelope.MessageId, auth.MessageId, StringComparison.Ordinal))
            {
                return !envelope.HasErrorCode && ParseAuthResult(span);
            }
        }

        return false;
    }

    private static async Task<FrameReadResult> ReceiveMessageAsync(
        ClientWebSocket socket,
        ArrayBufferWriter<byte> buffer,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            var memory = buffer.GetMemory(4096);
            var result = await socket.ReceiveAsync(memory, cancellationToken).ConfigureAwait(false);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                return FrameReadResult.Closed;
            }

            if (result.Count > 0)
            {
                if (buffer.WrittenCount + result.Count > MaxIncomingMessageBytes)
                {
                    throw new InvalidDataException($"Incoming WebSocket message exceeded limit of {MaxIncomingMessageBytes} bytes.");
                }

                buffer.Advance(result.Count);
            }

            if (result.EndOfMessage)
            {
                return result.MessageType == WebSocketMessageType.Text
                    ? FrameReadResult.Text
                    : FrameReadResult.Binary;
            }
        }
    }

    /// <inheritdoc />
    public async Task<LoginResults> GetAuthTokenAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(password);

        var wsUrl = string.IsNullOrWhiteSpace(_baseUrl) ? _parent.GetWebSocketUrl() : _baseUrl;
        var authMessage = new Message(Commands.AuthLogin)
            .AddRequired("username", username)
            .AddRequired("password", password);

        using var tempSocket = new ClientWebSocket();
        if (_options.KeepAliveInterval > TimeSpan.Zero)
        {
            tempSocket.Options.KeepAliveInterval = _options.KeepAliveInterval;
        }

        using var timeoutCts = CreateLinkedTimeoutCts(_options.ConnectTimeout, cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;

        try
        {
            await tempSocket.ConnectAsync(new Uri(wsUrl), effectiveToken).ConfigureAwait(false);
            await tempSocket.SendAsync(authMessage.ToUtf8Bytes(), WebSocketMessageType.Text, endOfMessage: true, effectiveToken).ConfigureAwait(false);

            var buffer = new ArrayBufferWriter<byte>(4096);
            while (!effectiveToken.IsCancellationRequested)
            {
                buffer.Clear();
                var frame = await ReceiveMessageAsync(tempSocket, buffer, effectiveToken).ConfigureAwait(false);
                if (frame == FrameReadResult.Closed)
                {
                    return new LoginResults { Success = false, Error = "Connection closed before authentication response." };
                }

                if (frame == FrameReadResult.Binary || buffer.WrittenCount == 0)
                    continue;

                var result = TryParseAuthLoginResponse(buffer.WrittenSpan, authMessage.MessageId, authMessage.Command, wsUrl);
                if (result is not null)
                    return result;
            }

            return new LoginResults { Success = false, Error = "Connection timed out." };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            return new LoginResults { Success = false, Error = "Connection timed out." };
        }
        catch (Exception ex)
        {
            return new LoginResults { Success = false, Error = ex.Message };
        }
        finally
        {
            await CloseSocketBoundedAsync(tempSocket, "AuthComplete", _options.ShutdownTimeout).ConfigureAwait(false);
        }
    }

    private static LoginResults? TryParseAuthLoginResponse(ReadOnlySpan<byte> utf8Json, string expectedMessageId, string command, string wsUrl)
    {
        var envelope = ScanEnvelope(utf8Json);
        if (!string.Equals(envelope.MessageId, expectedMessageId, StringComparison.Ordinal))
        {
            return null;
        }

        if (envelope.HasErrorCode)
        {
            var errorDetails = ResolveErrorDetails(in envelope, utf8Json);
            return new LoginResults
            {
                Success = false,
                Error = errorDetails ?? $"Music Assistant command '{command}' failed (error {envelope.ErrorCode})."
            };
        }

        var authResp = JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.AuthResponse);
        if (authResp?.Result is null)
        {
            return new LoginResults { Success = false, Error = "No response from server." };
        }

        if (!authResp.Result.Success)
        {
            return new LoginResults
            {
                Success = false,
                Error = authResp.Result.Error ?? "Authentication failed."
            };
        }

        return new LoginResults
        {
            Success = true,
            Credentials = new MusicAssistantCredentials
            {
                Token = authResp.Result.AccessToken,
                BaseUrl = wsUrl
            }
        };
    }

    /// <inheritdoc />
    public Task<T> SendAsync<T>(MessageBase message, CancellationToken cancellationToken = default)
        => SendAsync(message, JsonTypeInfoCache<T>.TypeInfo, cancellationToken);

    /// <summary>Sends a command message and awaits a typed response using an explicit <see cref="JsonTypeInfo{T}"/>.</summary>
    public Task<T> SendAsync<T>(MessageBase message, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(message);

        return SendCoreAsync(message, utf8Json =>
            JsonSerializer.Deserialize(utf8Json, typeInfo)
            ?? throw new MusicAssistantException($"Failed to deserialize response for command '{message.Command}' as {typeof(T).Name}.", message.Command),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task SendCommandAsync(MessageBase message, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(message);

        await SendCoreAsync(message, static _ => true, cancellationToken).ConfigureAwait(false);
    }

    private delegate TResult Utf8Parser<out TResult>(ReadOnlySpan<byte> utf8Json);

    private async Task<TResult> SendCoreAsync<TResult>(
        MessageBase message,
        Utf8Parser<TResult> parser,
        CancellationToken cancellationToken)
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("WebSocket client is not connected. Call ConnectAsync() first.");
        }

        var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new PendingRequest(
            message.Command,
            onComplete: utf8Json =>
            {
                try
                {
                    tcs.TrySetResult(parser(utf8Json));
                }
                catch (Exception ex)
                {
                    tcs.TrySetException(ex);
                }
            },
            onError: ex => tcs.TrySetException(ex));

        if (!_pending.TryAdd(message.MessageId, pending))
        {
            throw new InvalidOperationException($"Duplicate message ID '{message.MessageId}'.");
        }

        using var timeoutCts = CreateLinkedTimeoutCts(_options.DefaultRequestTimeout, cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        await using var reg = effectiveToken.CanBeCanceled
            ? effectiveToken.Register(() =>
            {
                if (_pending.TryRemove(message.MessageId, out _))
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        tcs.TrySetCanceled(cancellationToken);
                    }
                    else
                    {
                        tcs.TrySetException(new TimeoutException($"Music Assistant command '{message.Command}' timed out after {_options.DefaultRequestTimeout}."));
                    }
                }
            })
            : default;

        try
        {
            await SendRawAsync(message.ToUtf8Bytes(), effectiveToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _pending.TryRemove(message.MessageId, out _);
            tcs.TrySetCanceled(cancellationToken);
        }
        catch (OperationCanceledException) when (timeoutCts is { IsCancellationRequested: true })
        {
            _pending.TryRemove(message.MessageId, out _);
            tcs.TrySetException(new TimeoutException($"Music Assistant command '{message.Command}' timed out after {_options.DefaultRequestTimeout}."));
        }
        catch (Exception ex)
        {
            _pending.TryRemove(message.MessageId, out _);
            tcs.TrySetException(ex);
        }

        return await tcs.Task.ConfigureAwait(false);
    }

    private async Task SendRawAsync(ReadOnlyMemory<byte> utf8Bytes, CancellationToken cancellationToken)
    {
        if (FrameSenderOverride is not null)
        {
            FrameSenderOverride(Encoding.UTF8.GetString(utf8Bytes.Span));
            return;
        }

        await _sendSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var socket = _socket;
            if (socket is null || socket.State != WebSocketState.Open)
            {
                throw new InvalidOperationException("WebSocket client is not running.");
            }

            await socket.SendAsync(utf8Bytes, WebSocketMessageType.Text, endOfMessage: true, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            SafeRelease(_sendSemaphore);
        }
    }

    private async Task<bool> AuthenticateAsync(string token, CancellationToken cancellationToken)
    {
        var auth = new Auth
        {
            MessageId = $"auth-{Guid.NewGuid():N}"
        };
        auth.SetArg("token", token, MusicAssistantJsonContext.Default.String);

        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new PendingRequest(
            Commands.Auth,
            onComplete: utf8Json =>
            {
                try
                {
                    var authenticated = ParseAuthResult(utf8Json);
                    _isAuthenticated = authenticated;
                    tcs.TrySetResult(authenticated);
                }
                catch (Exception ex)
                {
                    _isAuthenticated = false;
                    tcs.TrySetException(ex);
                }
            },
            onError: ex =>
            {
                _isAuthenticated = false;
                _logger.LogWarning(ex, "WebSocket authentication rejected by server.");
                tcs.TrySetResult(false);
            });

        _pending.TryAdd(auth.MessageId, pending);

        await using var reg = cancellationToken.Register(() =>
        {
            if (_pending.TryRemove(auth.MessageId, out _))
            {
                tcs.TrySetCanceled(cancellationToken);
            }
        });

        try
        {
            await SendRawAsync(auth.ToUtf8Bytes(), cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _pending.TryRemove(auth.MessageId, out _);
            _isAuthenticated = false;
            tcs.TrySetException(ex);
        }

        return await tcs.Task.ConfigureAwait(false);
    }

    internal static bool ParseAuthResult(ReadOnlySpan<byte> utf8Json)
    {
        if (utf8Json.IsEmpty)
            return false;

        try
        {
            var reader = new Utf8JsonReader(utf8Json);
            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                return false;

            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                    continue;

                var isResult = reader.ValueTextEquals("result"u8);
                if (!reader.Read())
                    return false;

                if (!isResult)
                {
                    reader.Skip();
                    continue;
                }

                if (reader.TokenType == JsonTokenType.True)
                    return true;

                if (reader.TokenType == JsonTokenType.False || reader.TokenType == JsonTokenType.Null)
                    return false;

                if (reader.TokenType == JsonTokenType.StartObject)
                {
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                    {
                        if (reader.TokenType != JsonTokenType.PropertyName)
                            continue;

                        var isAuthenticated = reader.ValueTextEquals("authenticated"u8);
                        if (!reader.Read())
                            return false;

                        if (isAuthenticated)
                        {
                            if (reader.TokenType == JsonTokenType.False)
                                return false;
                            if (reader.TokenType == JsonTokenType.True)
                                return true;
                        }

                        reader.Skip();
                    }
                    return true;
                }

                return false;
            }

            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    internal void ProcessIncomingMessage(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        var byteCount = Encoding.UTF8.GetByteCount(text);
        if (byteCount <= 4096)
        {
            Span<byte> stackBytes = stackalloc byte[byteCount];
            var written = Encoding.UTF8.GetBytes(text, stackBytes);
            ProcessIncomingMessage(stackBytes[..written]);
        }
        else
        {
            var rented = ArrayPool<byte>.Shared.Rent(byteCount);
            try
            {
                var written = Encoding.UTF8.GetBytes(text, rented);
                ProcessIncomingMessage(rented.AsSpan(0, written));
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    internal void ProcessIncomingMessage(ReadOnlySpan<byte> utf8Json)
    {
        EnvelopeInfo envelope;
        try
        {
            envelope = ScanEnvelope(utf8Json);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse incoming WebSocket JSON.");
            return;
        }

        if (!envelope.IsObject)
            return;

        // Server greeting (contains server_id and no message_id).
        if (envelope.MessageId is null && envelope.HasServerId)
        {
            try
            {
                ServerInfo = JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.ServerInfo);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize ServerInfo greeting.");
            }
            return;
        }

        // Command response routing (supports error frames and partial: true chunk accumulation).
        if (envelope.MessageId is not null && _pending.TryGetValue(envelope.MessageId, out var pending))
        {
            if (envelope.HasErrorCode)
            {
                _pending.TryRemove(envelope.MessageId, out _);
                var errorDetails = ResolveErrorDetails(in envelope, utf8Json);
                var message = !string.IsNullOrWhiteSpace(errorDetails)
                    ? $"Music Assistant command '{pending.Command}' failed (error {envelope.ErrorCode}): {errorDetails}"
                    : $"Music Assistant command '{pending.Command}' failed (error {envelope.ErrorCode}).";
                pending.OnError(new MusicAssistantException(message, pending.Command, envelope.ErrorCode, errorDetails));
                return;
            }

            if (envelope.IsPartial)
            {
                if (!AppendPartialResult(pending, envelope.MessageId, utf8Json, envelope.ResultArrayStart, envelope.ResultArrayEnd))
                {
                    _pending.TryRemove(envelope.MessageId, out _);
                    pending.PartialBuffer = null;
                    pending.OnError(new InvalidDataException($"Accumulated partial WebSocket response exceeded limit of {MaxIncomingMessageBytes} bytes."));
                }
                return;
            }

            _pending.TryRemove(envelope.MessageId, out _);

            if (pending.PartialBuffer is not null)
            {
                if (!AppendPartialResult(pending, envelope.MessageId, utf8Json, envelope.ResultArrayStart, envelope.ResultArrayEnd))
                {
                    pending.PartialBuffer = null;
                    pending.OnError(new InvalidDataException($"Accumulated partial WebSocket response exceeded limit of {MaxIncomingMessageBytes} bytes."));
                    return;
                }
                pending.PartialBuffer.Write(PartialSuffix);
                pending.OnComplete(pending.PartialBuffer.WrittenSpan);
                return;
            }

            pending.OnComplete(utf8Json);
            return;
        }

        // Server event dispatch.
        if (envelope.EventName is not null)
        {
            DispatchEvent(utf8Json, envelope.EventName, envelope.ObjectId, envelope.QueueTimeData);
        }
    }

    private static bool AppendPartialResult(
        PendingRequest pending,
        string messageId,
        ReadOnlySpan<byte> utf8Json,
        int arrayStart,
        int arrayEnd)
    {
        if (pending.PartialBuffer is null)
        {
            var writerBuffer = new ArrayBufferWriter<byte>(Math.Max(4096, utf8Json.Length * 2));
            writerBuffer.Write(PartialPrefixStart);
            writerBuffer.Write("\""u8);
            writerBuffer.Write(JsonEncodedText.Encode(messageId).EncodedUtf8Bytes);
            writerBuffer.Write("\""u8);
            writerBuffer.Write(PartialPrefixEnd);
            pending.PartialBuffer = writerBuffer;
        }

        if (arrayStart < 0 || arrayEnd <= arrayStart + 1)
            return true;

        var interior = utf8Json.Slice(arrayStart + 1, arrayEnd - arrayStart - 2).Trim(" \t\r\n"u8);
        if (interior.IsEmpty)
            return true;

        var separatorBytes = pending.HasPartialElements ? 1 : 0;
        var remainingCapacity = MaxIncomingMessageBytes - separatorBytes - PartialSuffix.Length - pending.PartialBuffer.WrittenCount;
        if (interior.Length > remainingCapacity)
            return false;

        if (pending.HasPartialElements)
        {
            pending.PartialBuffer.Write(","u8);
        }
        pending.PartialBuffer.Write(interior);
        pending.HasPartialElements = true;
        return true;
    }

    private void DispatchEvent(ReadOnlySpan<byte> utf8Json, string eventName, string? objectId, float? queueTimeData)
    {
        try
        {
            var eventType = FallbackEnumConverter<EventType>.Parse(eventName);

            // Fast path for high-frequency queue_time_updated ticks: zero JsonSerializer call.
            if (eventType == EventType.QueueTimeUpdated && queueTimeData.HasValue)
            {
                PublishEvent(new PlayerQueueTimeUpdatedEventResponse
                {
                    EventName = EventType.QueueTimeUpdated,
                    ObjectId = objectId,
                    Data = queueTimeData.Value
                });
                return;
            }

            BaseEventResponse? typed = eventType switch
            {
                EventType.MediaItemAdded or EventType.MediaItemUpdated or EventType.MediaItemDeleted
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.MediaItemEventResponse),
                EventType.MediaItemPlayed
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.MediaItemEvent2Response),
                EventType.PlayerAdded or EventType.PlayerUpdated or EventType.PlayerRemoved
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerEventResponse),
                EventType.PlayerConfigUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerConfigEventResponse),
                EventType.QueueAdded or EventType.QueueUpdated or EventType.QueueItemsUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerQueueEventResponse),
                EventType.QueueTimeUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerQueueTimeUpdatedEventResponse),
                _ => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.BaseEventResponse)
            };

            if (typed is not null)
            {
                PublishEvent(typed);
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Music Assistant event payload '{EventName}'.", eventName);
        }
    }

    private void PublishEvent(BaseEventResponse ev)
    {
        _events.OnNext(ev, ex => _logger.LogError(ex, "Unhandled exception in WebSocket event subscriber."));
    }

    /// <summary>
    /// Dispatches lifecycle callbacks off the receive/reconnect loop thread so re-entrant
    /// DisconnectAsync/DisposeAsync calls or slow handlers cannot deadlock or stall frame reads.
    /// </summary>
    private void DispatchLifecycleEvent(Action callback)
    {
        _ = Task.Run(() => SafeInvoke(callback));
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

    private struct EnvelopeInfo
    {
        public bool IsObject;
        public string? MessageId;
        public bool HasServerId;
        public bool HasErrorCode;
        public int? ErrorCode;
        public string? ErrorDetails;
        public int DetailsStart;
        public int DetailsLength;
        public bool IsPartial;
        public string? EventName;
        public string? ObjectId;
        public float? QueueTimeData;
        public int ResultArrayStart;
        public int ResultArrayEnd;
    }

    private static EnvelopeInfo ScanEnvelope(ReadOnlySpan<byte> utf8Json)
    {
        var info = new EnvelopeInfo
        {
            ResultArrayStart = -1,
            ResultArrayEnd = -1
        };

        var reader = new Utf8JsonReader(utf8Json);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            return info;

        info.IsObject = true;

        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals("message_id"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.MessageId = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("server_id"u8))
            {
                if (!reader.Read()) break;
                info.HasServerId = true;
                reader.Skip();
            }
            else if (reader.ValueTextEquals("error_code"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType != JsonTokenType.Null)
                {
                    info.HasErrorCode = true;
                    if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var code))
                        info.ErrorCode = code;
                    else
                        reader.Skip();
                }
            }
            else if (reader.ValueTextEquals("details"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                {
                    info.ErrorDetails = reader.GetString();
                }
                else
                {
                    var start = (int)reader.TokenStartIndex;
                    reader.Skip();
                    var end = (int)reader.BytesConsumed;
                    info.DetailsStart = start;
                    info.DetailsLength = end - start;
                }
            }
            else if (reader.ValueTextEquals("partial"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.True)
                    info.IsPartial = true;
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("event"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.EventName = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("object_id"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.ObjectId = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("data"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.Number && reader.TryGetSingle(out var floatVal))
                    info.QueueTimeData = floatVal;
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("result"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.StartArray)
                {
                    info.ResultArrayStart = (int)reader.TokenStartIndex;
                    reader.Skip();
                    info.ResultArrayEnd = (int)reader.BytesConsumed;
                }
                else
                {
                    reader.Skip();
                }
            }
            else
            {
                if (!reader.Read()) break;
                reader.Skip();
            }
        }

        return info;
    }

    private static string? ResolveErrorDetails(in EnvelopeInfo envelope, ReadOnlySpan<byte> utf8Json)
    {
        if (envelope.ErrorDetails is not null)
            return envelope.ErrorDetails;

        if (envelope.DetailsLength > 0)
            return Encoding.UTF8.GetString(utf8Json.Slice(envelope.DetailsStart, envelope.DetailsLength));

        return null;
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
