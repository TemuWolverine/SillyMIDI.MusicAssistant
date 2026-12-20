#nullable enable
using System.Text.Json;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;
using SillyMIDI.MusicAssistant.Responses;

namespace SillyMIDI.MusicAssistant.WsExtensions;

public static partial class MusicAssistantClientWsExtensions
{
    /// <summary>Configure remote access settings.</summary>
    [ToRpc]
    public static Task<RemoteAccessInfoResponse> RemoteAccessConfigureAsync(this MusicAssistantClientWs c, bool enabled, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.RemoteAccessConfigure);
        m.Add("enabled", enabled);
        return SendAsync<RemoteAccessInfoResponse>(c, m, cancellationToken);
    }

    /// <summary>Get remote access information.</summary>
    [ToRpc]
    public static Task<RemoteAccessInfoResponse> RemoteAccessInfoAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.RemoteAccessInfo);
        return SendAsync<RemoteAccessInfoResponse>(c, m, cancellationToken);
    }

}
