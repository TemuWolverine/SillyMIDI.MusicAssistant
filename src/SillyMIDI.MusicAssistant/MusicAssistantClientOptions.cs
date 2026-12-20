using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Configuration options for <see cref="MusicAssistantClient"/>.
/// </summary>
public sealed class MusicAssistantClientOptions
{
    /// <summary>
    /// Base URI of the Music Assistant server (supports <c>http</c>, <c>https</c>, <c>ws</c>, <c>wss</c>, and reverse-proxy path prefixes).
    /// </summary>
    public Uri? BaseUri { get; set; }

    /// <summary>
    /// Optional bearer token used to authenticate RPC and WebSocket connections.
    /// </summary>
    public string? Token { get; set; }

    /// <summary>
    /// WebSocket keep-alive ping interval. Defaults to 30 seconds.
    /// </summary>
    public TimeSpan KeepAliveInterval { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Default timeout applied to individual RPC/WebSocket commands when not cancelled earlier. Defaults to 30 seconds.
    /// </summary>
    public TimeSpan DefaultRequestTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Timeout for establishing and authenticating the WebSocket connection. Defaults to 10 seconds.
    /// </summary>
    public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Maximum duration to wait for a graceful WebSocket close handshake before aborting the socket. Defaults to 500 ms.
    /// </summary>
    public TimeSpan ShutdownTimeout { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Whether the WebSocket client automatically reconnects and re-authenticates after unexpected disconnects. Defaults to <c>true</c>.
    /// </summary>
    public bool EnableAutoReconnect { get; set; } = true;

    /// <summary>
    /// Initial delay before attempting WebSocket reconnection after an unexpected disconnect. Defaults to 2 seconds.
    /// </summary>
    public TimeSpan ReconnectDelay { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Optional logger factory. Defaults to <see cref="NullLoggerFactory.Instance"/>.
    /// </summary>
    public ILoggerFactory? LoggerFactory { get; set; }

    /// <summary>
    /// Optional externally managed <see cref="HttpClient"/> for RPC and REST requests.
    /// When supplied, the client will not dispose it.
    /// </summary>
    public HttpClient? HttpClient { get; set; }
}
