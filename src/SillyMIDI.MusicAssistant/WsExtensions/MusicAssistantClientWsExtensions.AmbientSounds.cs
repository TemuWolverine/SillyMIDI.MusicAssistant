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
    /// <summary>Add a custom ambient sound by stream URL.</summary>
    [ToRpc]
    public static async Task<SoundEffectResponse> AmbientSoundsAddSoundAsync(this MusicAssistantClientWs c, string url, string name, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AmbientSoundsAddSound);
        m.AddRequired("url", url);
        m.AddRequired("name", name);
        return await SendAsync<SoundEffectResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a previously added custom ambient sound.</summary>
    [ToRpc]
    public static async Task AmbientSoundsRemoveSoundAsync(this MusicAssistantClientWs c, string url, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AmbientSoundsRemoveSound);
        m.AddRequired("url", url);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

}
