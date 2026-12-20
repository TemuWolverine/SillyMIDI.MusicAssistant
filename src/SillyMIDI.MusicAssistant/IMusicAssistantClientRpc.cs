using System.Text.Json.Serialization.Metadata;
using SillyMIDI.MusicAssistant.Messages;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Abstraction for the Music Assistant HTTP RPC / REST client.
/// </summary>
public interface IMusicAssistantClientRpc : IDisposable
{
    /// <summary>Sends a command message over HTTP RPC and deserializes the response payload.</summary>
    Task<T?> SendAsync<T>(MessageBase message, CancellationToken cancellationToken = default);

    /// <summary>Sends a command message over HTTP RPC and deserializes the response payload with an explicit <see cref="JsonTypeInfo{T}"/>.</summary>
    Task<T?> SendAsync<T>(MessageBase message, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken = default);

    /// <summary>Sends a command message over HTTP RPC with no expected return payload.</summary>
    Task SendAsync(MessageBase message, CancellationToken cancellationToken = default);
}
