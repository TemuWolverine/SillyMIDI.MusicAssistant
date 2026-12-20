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
    /// <summary>Add a radio station.</summary>
    [ToRpc]
    public static async Task<RadioResponse> BuiltinAddRadioAsync(this MusicAssistantClientWs c, string url, string name, string? imageUrl = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.BuiltinAddRadio);
        m.AddRequired("url", url);
        m.AddRequired("name", name);
        m.Add("image_url", imageUrl);
        return await SendAsync<RadioResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add a track.</summary>
    [ToRpc]
    public static async Task<TrackResponse> BuiltinAddTrackAsync(this MusicAssistantClientWs c, string url, string name, string? imageUrl = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.BuiltinAddTrack);
        m.AddRequired("url", url);
        m.AddRequired("name", name);
        m.Add("image_url", imageUrl);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
