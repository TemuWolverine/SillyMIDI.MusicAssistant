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
    /// <summary>Add a media item to the party queue. This is the primary API for guests to add songs. The provider handles all queue logic including priority positioning for guest items.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> PartyAddToQueueAsync(this MusicAssistantClientWs c, string uri, bool? boost = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyAddToQueue);
        m.AddRequired("uri", uri);
        m.Add("boost", boost);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Boost an existing queue item by moving it to the boosted section. Finds the item in the queue, marks it as boosted, and moves it to the end of the boosted priority section (right after the currently playing track).</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> PartyBoostQueueItemAsync(this MusicAssistantClientWs c, string queueItemId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyBoostQueueItem);
        m.AddRequired("queue_item_id", queueItemId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return whether the given guest web player can listen in on the party audio.</summary>
    [ToRpc]
    public static async Task<BooleanResponse> PartyCanListenInAsync(this MusicAssistantClientWs c, string webPlayerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyCanListenIn);
        m.AddRequired("web_player_id", webPlayerId);
        return await SendAsync<BooleanResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the party configuration for guest rate limiting.</summary>
    [ToRpc]
    public static async Task<PartyConfigResponse> PartyConfigAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyConfig);
        return await SendAsync<PartyConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Attach a guest's web player to the party audio.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> PartyListenInAsync(this MusicAssistantClientWs c, string webPlayerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyListenIn);
        m.AddRequired("web_player_id", webPlayerId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the configured party player/queue ID. In remote mode, returns the queue of the session's virtual player. When configured to auto, returns the first active playing queue, falling back to any paused queue, then any available queue.</summary>
    [ToRpc]
    public static async Task<StringResponse> PartyPlayerAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyPlayer);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Vote to skip the currently playing track. The track is skipped once the configured number of distinct guests voted for it. A guest voting twice on the same track is not counted again. A vote for a track that is no longer playing is not counted.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> PartySkipAsync(this MusicAssistantClientWs c, string? queueItemId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartySkip);
        m.Add("queue_item_id", queueItemId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Detach a guest's web player from the party audio.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> PartyStopListenInAsync(this MusicAssistantClientWs c, string webPlayerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyStopListenIn);
        m.AddRequired("web_player_id", webPlayerId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the guest access URL for party. When an external URL or remote access is configured, returns a URL that works from anywhere. Otherwise, returns a local URL that only works on the same network.</summary>
    [ToRpc]
    public static async Task<StringResponse> PartyUrlAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PartyUrl);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
