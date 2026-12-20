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
    /// <summary>Return the track count and approximate total duration for the given rules.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> SmartPlaylistsCountTracksAsync(this MusicAssistantClientWs c, Dictionary<string, JsonElement> rules, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsCountTracks);
        m.Add("rules", rules, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a new smart playlist with the given rules.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> SmartPlaylistsCreateAsync(this MusicAssistantClientWs c, string name, Dictionary<string, JsonElement> rules, bool? isDynamic = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsCreate);
        m.AddRequired("name", name);
        m.Add("rules", rules, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        m.Add("is_dynamic", isDynamic);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Evaluate rules once and create a static (non-dynamic) builtin playlist.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> SmartPlaylistsGenerateAsync(this MusicAssistantClientWs c, string name, Dictionary<string, JsonElement> rules, int? count = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsGenerate);
        m.AddRequired("name", name);
        m.Add("rules", rules, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        m.Add("count", count);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the smart playlist rules for the given playlist id.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> SmartPlaylistsGetRulesAsync(this MusicAssistantClientWs c, string playlistId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsGetRules);
        m.AddRequired("playlist_id", playlistId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return list of all smart playlist IDs and their rule summaries.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> SmartPlaylistsListAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsList);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a preview of tracks matching the given rules.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> SmartPlaylistsPreviewTracksAsync(this MusicAssistantClientWs c, Dictionary<string, JsonElement> rules, int? limit = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsPreviewTracks);
        m.Add("rules", rules, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        m.Add("limit", limit);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update the rules for an existing smart playlist.</summary>
    [ToRpc]
    public static async Task SmartPlaylistsUpdateRulesAsync(this MusicAssistantClientWs c, string playlistId, Dictionary<string, JsonElement> rules, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SmartPlaylistsUpdateRules);
        m.AddRequired("playlist_id", playlistId);
        m.Add("rules", rules, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

}
