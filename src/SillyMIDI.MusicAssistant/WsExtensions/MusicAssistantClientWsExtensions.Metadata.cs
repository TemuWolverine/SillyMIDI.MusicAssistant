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
    /// <summary>Get the color palette extracted from a (proxied) image. The palette follows the Sendspin color@v1 spec (primary, accent, on_dark, on_light, background_dark and background_light). Results are cached, so repeated requests for the same image are cheap.</summary>
    [ToRpc]
    public static async Task<MediaItemPaletteResponse> MetadataGetImagePaletteAsync(this MusicAssistantClientWs c, string imageId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MetadataGetImagePalette);
        m.AddRequired("image_id", imageId);
        return await SendAsync<MediaItemPaletteResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get lyrics for given track from metadata providers. Returns a tuple of (lyrics, lrc_lyrics) if found.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MetadataGetTrackLyricsAsync(this MusicAssistantClientWs c, Track track, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MetadataGetTrackLyrics);
        m.Add("track", track, MusicAssistantJsonContext.Default.Track);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set the default preferred language. Reasoning behind this is that the backend can not make a wise choice for the default, so relies on some external source that knows better to set this info, like the frontend or a streaming provider. Can only be set once (by this call or the user).</summary>
    [ToRpc]
    public static async Task MetadataSetDefaultPreferredLanguageAsync(this MusicAssistantClientWs c, string lang, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MetadataSetDefaultPreferredLanguage);
        m.AddRequired("lang", lang);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set the preferred language. Note that this will not modify any existing metadata, but will be used for future lookups.</summary>
    [ToRpc]
    public static async Task MetadataSetPreferredLanguageAsync(this MusicAssistantClientWs c, string lang, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MetadataSetPreferredLanguage);
        m.AddRequired("lang", lang);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get/update extra/enhanced metadata for/on given MediaItem.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MetadataUpdateMetadataAsync(this MusicAssistantClientWs c, JsonElement item, bool? forceRefresh = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MetadataUpdateMetadata);
        m.Add("item", item);
        m.Add("force_refresh", forceRefresh);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
