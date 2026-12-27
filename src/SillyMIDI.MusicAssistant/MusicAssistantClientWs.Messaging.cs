using System.Buffers;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Logging;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models.Auth;

namespace SillyMIDI.MusicAssistant;

public partial class MusicAssistantClientWs
{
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
}
