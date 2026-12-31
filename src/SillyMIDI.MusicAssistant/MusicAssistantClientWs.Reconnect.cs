using System.Buffers;
using System.Net.WebSockets;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SillyMIDI.MusicAssistant.Messages;

namespace SillyMIDI.MusicAssistant;

public partial class MusicAssistantClientWs
{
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

        var loopExited = loopTask is null;
        if (loopTask is not null)
        {
            try
            {
                var waitTimeout = _options.ShutdownTimeout > TimeSpan.Zero
                    ? _options.ShutdownTimeout
                    : TimeSpan.FromMilliseconds(500);
                await loopTask.WaitAsync(waitTimeout).ConfigureAwait(false);
                loopExited = true;
            }
            catch
            {
                // Best-effort drain of receive loop.
            }
        }

        if (loopExited)
        {
            socket?.Dispose();
            loopCts?.Dispose();
        }
        else if (loopTask is not null)
        {
            try { socket?.Abort(); } catch { }
            _ = loopTask.ContinueWith(
                static (_, state) =>
                {
                    var (pendingSocket, pendingCts) = ((ClientWebSocket?, CancellationTokenSource?))state!;
                    pendingSocket?.Dispose();
                    pendingCts?.Dispose();
                },
                (socket, loopCts),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }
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
        const int maxConsecutiveAuthFailures = 3;
        var consecutiveAuthFailures = 0;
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
                if (string.IsNullOrEmpty(token))
                {
                    var authEx = new InvalidOperationException("Cannot re-authenticate WebSocket without a valid token.");
                    _logger.LogWarning("{Message}", authEx.Message);
                    socket.Dispose();
                    socket = null;
                    DispatchLifecycleEvent(() => AuthenticationFailed?.Invoke(authEx));
                    return null;
                }

                var authenticated = await AuthenticateDirectOnSocketAsync(socket, token, buffer, connectToken).ConfigureAwait(false);
                if (!authenticated)
                {
                    consecutiveAuthFailures++;
                    var authEx = new InvalidOperationException("WebSocket re-authentication rejected by server.");
                    _logger.LogWarning("{Message} (attempt {Attempt}/{MaxAttempts})", authEx.Message, consecutiveAuthFailures, maxConsecutiveAuthFailures);
                    socket.Dispose();
                    socket = null;
                    DispatchLifecycleEvent(() => AuthenticationFailed?.Invoke(authEx));
                    if (consecutiveAuthFailures >= maxConsecutiveAuthFailures)
                    {
                        return null;
                    }
                    delay = NextBackoffDelay(delay);
                    continue;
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
                consecutiveAuthFailures = 0;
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
}
