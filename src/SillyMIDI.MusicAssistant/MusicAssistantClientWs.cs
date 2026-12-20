using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SillyMIDI.MusicAssistant.Events;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;
using Websocket.Client;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Hardened WebSocket transport client for Music Assistant built on <see cref="WebsocketClient"/>.
/// Supports chunked (<c>partial: true</c>) responses, structured error frames, timeouts, cancellation,
/// isolated credential login, reusable reconnect lifecycle, and trim/AOT-safe serialization.
/// </summary>
public class MusicAssistantClientWs : IMusicAssistantClientWs
{
    private sealed class PendingRequest
    {
        public string Command { get; }
        public Action<string> OnComplete { get; }
        public Action<Exception> OnError { get; }
        public List<string>? PartialArrayElements { get; set; }

        public PendingRequest(string command, Action<string> onComplete, Action<Exception> onError)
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
    private readonly ConcurrentDictionary<string, PendingRequest> _pending = new(StringComparer.Ordinal);
    private readonly Subject<BaseEventResponse> _subject = new();

    private WebsocketClient? _client;
    private IDisposable? _messageSubscription;
    private IDisposable? _reconnectionSubscription;
    private string _baseUrl;
    private string _token = string.Empty;
    private volatile bool _isAuthenticated;
    private bool _disposed;

    // Test hook allowing deterministic unit testing without a live WebSocket server.
    internal Action<string>? FrameSenderOverride { get; set; }

    /// <inheritdoc />
    public IObservable<BaseEventResponse> Events => _subject.AsObservable();

    /// <inheritdoc />
    public ServerInfo? ServerInfo { get; private set; }

    /// <inheritdoc />
    public bool IsConnected => FrameSenderOverride is not null || (_client is not null && _client.IsRunning);

    /// <inheritdoc />
    public bool IsAuthenticated => _isAuthenticated;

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
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _connectSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (IsConnected && _isAuthenticated)
                return true;

            if (string.IsNullOrWhiteSpace(_baseUrl))
            {
                _baseUrl = _parent.GetWebSocketUrl();
            }

            await TearDownSocketAsync().ConfigureAwait(false);
            _isAuthenticated = false;
            ServerInfo = null;

            var keepAlive = _options.KeepAliveInterval;
            ClientWebSocket Factory() => new()
            {
                Options = { KeepAliveInterval = keepAlive }
            };

            _client = new WebsocketClient(new Uri(_baseUrl), Factory);

            _reconnectionSubscription = _client.ReconnectionHappened.Subscribe(info =>
            {
                if (info.Type == ReconnectionType.Initial)
                    return;

                _logger.LogInformation("WebSocket reconnected ({Type}); re-authenticating.", info.Type);
                _isAuthenticated = false;
                var currentToken = GetEffectiveToken();
                if (!string.IsNullOrEmpty(currentToken))
                {
                    _ = AuthenticateAsync(currentToken, CancellationToken.None);
                }
            });

            _messageSubscription = _client.MessageReceived.Subscribe(msg =>
            {
                if (!string.IsNullOrEmpty(msg.Text))
                {
                    ProcessIncomingMessage(msg.Text);
                }
            });

            await _client.StartOrFail().ConfigureAwait(false);

            var token = GetEffectiveToken();
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogWarning("No authentication token configured for WebSocket connection.");
                return false;
            }

            using var connectTimeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (_options.ConnectTimeout > TimeSpan.Zero && _options.ConnectTimeout != Timeout.InfiniteTimeSpan)
            {
                connectTimeoutCts.CancelAfter(_options.ConnectTimeout);
            }

            return await AuthenticateAsync(token, connectTimeoutCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("WebSocket connection or authentication timed out/cancelled.");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WebSocket connection failed.");
            return false;
        }
        finally
        {
            _connectSemaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task DisconnectAsync()
    {
        await _connectSemaphore.WaitAsync().ConfigureAwait(false);
        try
        {
            _isAuthenticated = false;
            FailAllPending(new OperationCanceledException("WebSocket client disconnected."));
            await TearDownSocketAsync().ConfigureAwait(false);
        }
        finally
        {
            _connectSemaphore.Release();
        }
    }

    private async Task TearDownSocketAsync()
    {
        var client = _client;
        _client = null;

        _reconnectionSubscription?.Dispose();
        _reconnectionSubscription = null;
        _messageSubscription?.Dispose();
        _messageSubscription = null;

        if (client is not null)
        {
            try
            {
                client.IsReconnectionEnabled = false;
                if (client.IsRunning)
                {
                    await client.Stop(WebSocketCloseStatus.NormalClosure, "Shutdown").ConfigureAwait(false);
                    if (client.IsRunning)
                    {
                        client.NativeClient?.Abort();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Error stopping WebSocket client.");
            }
            finally
            {
                client.Dispose();
            }
        }
    }

    /// <inheritdoc />
    public async Task<LoginResults> GetAuthTokenAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(password);

        var wsUrl = string.IsNullOrWhiteSpace(_baseUrl) ? _parent.GetWebSocketUrl() : _baseUrl;
        var tcs = new TaskCompletionSource<LoginResults>(TaskCreationOptions.RunContinuationsAsynchronously);

        var authMessage = new Message(Commands.AuthLogin)
            .AddRequired("username", username)
            .AddRequired("password", password);

        var keepAlive = _options.KeepAliveInterval;
        using var tempClient = new WebsocketClient(new Uri(wsUrl), () => new ClientWebSocket
        {
            Options = { KeepAliveInterval = keepAlive }
        });
        tempClient.IsReconnectionEnabled = false;

        using var sub = tempClient.MessageReceived.Subscribe(msg =>
        {
            if (string.IsNullOrEmpty(msg.Text))
                return;

            try
            {
                using var doc = JsonDocument.Parse(msg.Text);
                var root = doc.RootElement;
                if (!root.TryGetProperty("message_id", out var idProp) ||
                    idProp.GetString() != authMessage.MessageId)
                {
                    return;
                }

                if (TryExtractError(root, authMessage.Command, out var ex))
                {
                    tcs.TrySetResult(new LoginResults
                    {
                        Success = false,
                        Error = ex.Details ?? ex.Message
                    });
                    return;
                }

                var authResp = JsonSerializer.Deserialize(msg.Text, MusicAssistantJsonContext.Default.AuthResponse);
                if (authResp?.Result is null)
                {
                    tcs.TrySetResult(new LoginResults { Success = false, Error = "No response from server." });
                    return;
                }

                if (!authResp.Result.Success)
                {
                    tcs.TrySetResult(new LoginResults
                    {
                        Success = false,
                        Error = authResp.Result.Error ?? "Authentication failed."
                    });
                    return;
                }

                tcs.TrySetResult(new LoginResults
                {
                    Success = true,
                    Credentials = new MusicAssistantCredentials
                    {
                        Token = authResp.Result.AccessToken,
                        BaseUrl = wsUrl
                    }
                });
            }
            catch (Exception parseEx)
            {
                tcs.TrySetResult(new LoginResults { Success = false, Error = parseEx.Message });
            }
        });

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (_options.ConnectTimeout > TimeSpan.Zero && _options.ConnectTimeout != Timeout.InfiniteTimeSpan)
        {
            timeoutCts.CancelAfter(_options.ConnectTimeout);
        }

        try
        {
            await tempClient.StartOrFail().ConfigureAwait(false);
            tempClient.Send(authMessage.ToJson());

            await using var reg = timeoutCts.Token.Register(() =>
                tcs.TrySetResult(new LoginResults { Success = false, Error = "Connection timed out." }));

            return await tcs.Task.ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            return new LoginResults { Success = false, Error = ex.Message };
        }
        finally
        {
            try
            {
                if (tempClient.IsRunning)
                {
                    await tempClient.Stop(WebSocketCloseStatus.NormalClosure, "AuthComplete").ConfigureAwait(false);
                }
            }
            catch
            {
                // Best-effort cleanup of temporary auth socket.
            }
        }
    }

    /// <inheritdoc />
    public Task<T> SendAsync<T>(MessageBase message, CancellationToken cancellationToken = default)
    {
        if (MusicAssistantJsonContext.Default.GetTypeInfo(typeof(T)) is not JsonTypeInfo<T> typeInfo)
        {
            throw new NotSupportedException($"Type '{typeof(T).FullName}' is not registered in {nameof(MusicAssistantJsonContext)}.");
        }

        return SendAsync(message, typeInfo, cancellationToken);
    }

    /// <summary>Sends a command message and awaits a typed response using an explicit <see cref="JsonTypeInfo{T}"/>.</summary>
    public Task<T> SendAsync<T>(MessageBase message, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(message);

        return SendCoreAsync(message, json =>
        {
            var result = JsonSerializer.Deserialize(json, typeInfo);
            if (result is null)
            {
                throw new MusicAssistantException($"Failed to deserialize response for command '{message.Command}' as {typeof(T).Name}.", message.Command);
            }
            return result;
        }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SendCommandAsync(MessageBase message, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(message);

        await SendCoreAsync(message, _ => true, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResult> SendCoreAsync<TResult>(
        MessageBase message,
        Func<string, TResult> parser,
        CancellationToken cancellationToken)
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("WebSocket client is not connected. Call ConnectAsync() first.");
        }

        var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new PendingRequest(
            message.Command,
            onComplete: json =>
            {
                try
                {
                    tcs.TrySetResult(parser(json));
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

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (_options.DefaultRequestTimeout > TimeSpan.Zero && _options.DefaultRequestTimeout != Timeout.InfiniteTimeSpan)
        {
            timeoutCts.CancelAfter(_options.DefaultRequestTimeout);
        }

        await using var reg = timeoutCts.Token.Register(() =>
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
        });

        try
        {
            SendRaw(message.ToJson());
        }
        catch (Exception ex)
        {
            _pending.TryRemove(message.MessageId, out _);
            tcs.TrySetException(ex);
        }

        return await tcs.Task.ConfigureAwait(false);
    }

    private void SendRaw(string json)
    {
        if (FrameSenderOverride is not null)
        {
            FrameSenderOverride(json);
            return;
        }

        if (_client is null || !_client.IsRunning)
        {
            throw new InvalidOperationException("WebSocket client is not running.");
        }

        _client.Send(json);
    }

    private async Task<bool> AuthenticateAsync(string token, CancellationToken cancellationToken)
    {
        var auth = new Auth
        {
            MessageId = $"auth-{Guid.NewGuid()}"
        };
        auth.SetArg("token", token, MusicAssistantJsonContext.Default.String);

        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = new PendingRequest(
            Commands.Auth,
            onComplete: json =>
            {
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("result", out var resultProp) &&
                        resultProp.ValueKind == JsonValueKind.Object &&
                        resultProp.TryGetProperty("authenticated", out var authProp) &&
                        authProp.ValueKind == JsonValueKind.False)
                    {
                        _isAuthenticated = false;
                        tcs.TrySetResult(false);
                        return;
                    }

                    _isAuthenticated = true;
                    tcs.TrySetResult(true);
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

        SendRaw(auth.ToJson());
        return await tcs.Task.ConfigureAwait(false);
    }

    internal void ProcessIncomingMessage(string text)
    {
        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(text);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse incoming WebSocket JSON.");
            return;
        }

        using (doc)
        {
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return;

            // Server greeting (contains server_id and no message_id).
            if (!root.TryGetProperty("message_id", out var messageIdProp) &&
                root.TryGetProperty("server_id", out _))
            {
                try
                {
                    ServerInfo = JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.ServerInfo);
                }
                catch (JsonException ex)
                {
                    _logger.LogWarning(ex, "Failed to deserialize ServerInfo greeting.");
                }
                return;
            }

            // Command response routing (supports error frames and partial: true chunk accumulation).
            if (messageIdProp.ValueKind == JsonValueKind.String)
            {
                var messageId = messageIdProp.GetString();
                if (messageId is not null && _pending.TryGetValue(messageId, out var pending))
                {
                    if (TryExtractError(root, pending.Command, out var errorException))
                    {
                        _pending.TryRemove(messageId, out _);
                        pending.OnError(errorException);
                        return;
                    }

                    var isPartial = root.TryGetProperty("partial", out var partialProp) &&
                                    partialProp.ValueKind == JsonValueKind.True;

                    if (isPartial)
                    {
                        pending.PartialArrayElements ??= [];
                        if (root.TryGetProperty("result", out var partialResult) &&
                            partialResult.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in partialResult.EnumerateArray())
                            {
                                pending.PartialArrayElements.Add(item.GetRawText());
                            }
                        }
                        return;
                    }

                    _pending.TryRemove(messageId, out _);

                    if (pending.PartialArrayElements is { Count: > 0 })
                    {
                        if (root.TryGetProperty("result", out var finalResult) &&
                            finalResult.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in finalResult.EnumerateArray())
                            {
                                pending.PartialArrayElements.Add(item.GetRawText());
                            }
                        }

                        var sb = new StringBuilder();
                        sb.Append("{\"message_id\":");
                        sb.Append(JsonSerializer.Serialize(messageId, MusicAssistantJsonContext.Default.String));
                        sb.Append(",\"partial\":false,\"result\":[");
                        sb.AppendJoin(',', pending.PartialArrayElements);
                        sb.Append("]}");
                        pending.OnComplete(sb.ToString());
                        return;
                    }

                    pending.OnComplete(text);
                    return;
                }
            }

            // Server event dispatch.
            if (root.TryGetProperty("event", out _))
            {
                DispatchEvent(text);
            }
        }
    }

    private void DispatchEvent(string text)
    {
        try
        {
            var baseEvent = JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.BaseEventResponse);
            if (baseEvent is null)
                return;

            BaseEventResponse? typed = baseEvent.EventName switch
            {
                EventType.MediaItemAdded or EventType.MediaItemUpdated or EventType.MediaItemDeleted
                    => JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.MediaItemEventResponse),
                EventType.MediaItemPlayed
                    => JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.MediaItemEvent2Response),
                EventType.PlayerAdded or EventType.PlayerUpdated or EventType.PlayerRemoved or EventType.PlayerConfigUpdated
                    => JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.PlayerEventResponse),
                EventType.QueueAdded or EventType.QueueUpdated or EventType.QueueItemsUpdated
                    => JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.PlayerQueueEventResponse),
                EventType.QueueTimeUpdated
                    => JsonSerializer.Deserialize(text, MusicAssistantJsonContext.Default.PlayerQueueTimeUpdatedEventResponse),
                _ => baseEvent
            };

            if (typed is not null)
            {
                _subject.OnNext(typed);
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Music Assistant event payload.");
        }
    }

    private static bool TryExtractError(JsonElement root, string command, out MusicAssistantException exception)
    {
        if (root.TryGetProperty("error_code", out var errorCodeProp) && errorCodeProp.ValueKind != JsonValueKind.Null)
        {
            int? code = errorCodeProp.TryGetInt32(out var parsedCode) ? parsedCode : null;
            string? details = null;
            if (root.TryGetProperty("details", out var detailsProp))
            {
                details = detailsProp.ValueKind == JsonValueKind.String
                    ? detailsProp.GetString()
                    : detailsProp.GetRawText();
            }

            var message = !string.IsNullOrWhiteSpace(details)
                ? $"Music Assistant command '{command}' failed (error {code}): {details}"
                : $"Music Assistant command '{command}' failed (error {code}).";

            exception = new MusicAssistantException(message, command, code, details);
            return true;
        }

        exception = null!;
        return false;
    }

    private void FailAllPending(Exception exception)
    {
        foreach (var key in _pending.Keys.ToArray())
        {
            if (_pending.TryRemove(key, out var pending))
            {
                pending.OnError(exception);
            }
        }
    }

    private string GetEffectiveToken() => !string.IsNullOrEmpty(_token) ? _token : (_parent.GetToken() ?? string.Empty);

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _isAuthenticated = false;
        FailAllPending(new ObjectDisposedException(nameof(MusicAssistantClientWs)));

        _reconnectionSubscription?.Dispose();
        _messageSubscription?.Dispose();
        _client?.Dispose();
        _subject.OnCompleted();
        _subject.Dispose();
        _connectSemaphore.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        await DisconnectAsync().ConfigureAwait(false);
        _disposed = true;
        _subject.OnCompleted();
        _subject.Dispose();
        _connectSemaphore.Dispose();
        GC.SuppressFinalize(this);
    }
}
