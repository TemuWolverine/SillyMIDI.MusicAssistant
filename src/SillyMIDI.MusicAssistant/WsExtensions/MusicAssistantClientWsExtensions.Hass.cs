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
    /// <summary>Search the Home Assistant entities that can be used as a player control. Music Assistant's own players are never part of the result. Consecutive searches are served from a short lived cache that an entity registry change drops right away, so a newly added or removed entity shows up immediately, while a device or area rename can lag by up to a minute.</summary>
    [ToRpc]
    public static async Task<HassControlEntitySearchResultResponse> HassSearchControlEntitiesAsync(this MusicAssistantClientWs c, string? search = null, string? controlType = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.HassSearchControlEntities);
        m.Add("search", search);
        m.Add("control_type", controlType);
        m.Add("limit", limit);
        return await SendAsync<HassControlEntitySearchResultResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
