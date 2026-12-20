using SillyMIDI.MusicAssistant.Messages;

namespace SillyMIDI.MusicAssistant.WsExtensions;

public static partial class MusicAssistantClientWsExtensions
{
    internal static Task<T> SendAsync<T>(MusicAssistantClientWs client, MessageBase message, CancellationToken cancellationToken = default)
        => client.SendAsync<T>(message, cancellationToken);

    internal static Task SendCommandAsync(MusicAssistantClientWs client, MessageBase message, CancellationToken cancellationToken = default)
        => client.SendCommandAsync(message, cancellationToken);
}
