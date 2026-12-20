using SillyMIDI.MusicAssistant.Events;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Abstraction for the Music Assistant WebSocket client.
/// </summary>
public interface IMusicAssistantClientWs : IAsyncDisposable, IDisposable
{
    /// <summary>Gets an observable stream of server events.</summary>
    IObservable<BaseEventResponse> Events { get; }

    /// <summary>Gets the server info received during the WebSocket handshake greeting, if available.</summary>
    ServerInfo? ServerInfo { get; }

    /// <summary>Gets whether the underlying WebSocket is currently running.</summary>
    bool IsConnected { get; }

    /// <summary>Gets whether the current WebSocket session has authenticated successfully.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Connects to the WebSocket server and authenticates using the configured token.</summary>
    Task<bool> ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>Disconnects from the WebSocket server while keeping the client reusable for future reconnections.</summary>
    Task DisconnectAsync();

    /// <summary>Authenticates with username and password over an isolated WebSocket connection to obtain a token.</summary>
    Task<LoginResults> GetAuthTokenAsync(string username, string password, CancellationToken cancellationToken = default);

    /// <summary>Sends a command message and awaits a typed response envelope.</summary>
    Task<T> SendAsync<T>(MessageBase message, CancellationToken cancellationToken = default);

    /// <summary>Sends a command message that returns no result (<c>null</c>).</summary>
    Task SendCommandAsync(MessageBase message, CancellationToken cancellationToken = default);
}
