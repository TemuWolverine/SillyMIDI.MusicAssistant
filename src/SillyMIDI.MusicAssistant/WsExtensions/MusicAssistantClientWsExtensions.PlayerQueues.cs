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
    /// <summary>Add the items of a queue to an existing library playlist.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> PlayerQueuesAddToPlaylistAsync(this MusicAssistantClientWs c, string queueId, string dbPlaylistId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesAddToPlaylist);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("user", user);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the queues of the players the calling user may use, and the ones they play.</summary>
    [ToRpc]
    public static async Task<PlayersQueuesResponse> PlayerQueuesAllAsync(this MusicAssistantClientWs c, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesAll);
        m.Add("user", user);
        return await SendAsync<PlayersQueuesResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Configure Autoplay setting on the queue. Autoplay can not be enabled while repeat is on. Disabling it removes the tracks it added that are still to play.</summary>
    [ToRpc]
    public static async Task PlayerQueuesAutoplayAsync(this MusicAssistantClientWs c, string queueId, bool autoplayEnabled, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesAutoplay);
        m.AddRequired("queue_id", queueId);
        m.Add("autoplay_enabled", autoplayEnabled);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Clear all items in the queue, switching shuffle off with them.</summary>
    [ToRpc]
    public static async Task PlayerQueuesClearAsync(this MusicAssistantClientWs c, string queueId, bool? skipStop = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesClear);
        m.AddRequired("queue_id", queueId);
        m.Add("skip_stop", skipStop);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Enable or disable crossfade on the queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesCrossfadeAsync(this MusicAssistantClientWs c, string queueId, bool crossfadeEnabled, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesCrossfade);
        m.AddRequired("queue_id", queueId);
        m.Add("crossfade_enabled", crossfadeEnabled);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete item (by id or index) from the queue. An item that was already played, is playing or is lined up next can not be deleted.</summary>
    [ToRpc]
    public static async Task PlayerQueuesDeleteItemAsync(this MusicAssistantClientWs c, string queueId, string itemIdOrIndex, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesDeleteItem);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("item_id_or_index", itemIdOrIndex);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the queue, if the calling user may use its player or one playing it.</summary>
    [ToRpc]
    public static async Task<PlayerQueueResponse> PlayerQueuesGetAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesGet);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        return await SendAsync<PlayerQueueResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the active queue of the player, if the calling user may use it.</summary>
    [ToRpc]
    public static async Task<PlayerQueueResponse> PlayerQueuesGetActiveQueueAsync(this MusicAssistantClientWs c, string playerId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesGetActiveQueue);
        m.AddRequired("player_id", playerId);
        m.Add("user", user);
        return await SendAsync<PlayerQueueResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the items of the queue, if the calling user may use its player or one playing it.</summary>
    [ToRpc]
    public static async Task<PlayerQueueItemsResponse> PlayerQueuesItemsAsync(this MusicAssistantClientWs c, string queueId, int? limit = null, int? offset = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesItems);
        m.AddRequired("queue_id", queueId);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("user", user);
        return await SendAsync<PlayerQueueItemsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Move queue item x up/down the queue. An item that was already played, is playing or is lined up next can not be moved; a move that would land before such an item or past the end of the queue does nothing.</summary>
    [ToRpc]
    public static async Task PlayerQueuesMoveItemAsync(this MusicAssistantClientWs c, string queueId, string queueItemId, int? posShift = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesMoveItem);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("queue_item_id", queueItemId);
        m.Add("pos_shift", posShift);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Move queue item to the end of the queue, in front of the tracks Autoplay added. An item that was already played, is playing or is lined up next can not be moved.</summary>
    [ToRpc]
    public static async Task PlayerQueuesMoveItemEndAsync(this MusicAssistantClientWs c, string queueId, string queueItemId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesMoveItemEnd);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("queue_item_id", queueItemId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle NEXT TRACK command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesNextAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesNext);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Configure the audio overlay for the given queue. The audio overlay mixes a looping sound effect (e.g. rain or white noise) into the queue's audio stream. Changes take effect immediately: if the queue is playing, playback is restarted from the current position.</summary>
    [ToRpc]
    public static async Task PlayerQueuesOverlayAsync(this MusicAssistantClientWs c, string queueId, bool? enabled = null, string? source = null, int? volume = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesOverlay);
        m.AddRequired("queue_id", queueId);
        m.Add("enabled", enabled);
        m.Add("source", source);
        m.Add("volume", volume);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle PAUSE command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPauseAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPause);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle PLAY command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPlayAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPlay);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Play item at index (or item_id) X in queue. An item that can not be played is skipped for the first playable item after it.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPlayIndexAsync(this MusicAssistantClientWs c, string queueId, string index, int? seekPosition = null, bool? fadeIn = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPlayIndex);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("index", index);
        m.Add("seek_position", seekPosition);
        m.Add("fade_in", fadeIn);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Play media item(s) on the given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPlayMediaAsync(this MusicAssistantClientWs c, string queueId, JsonElement media, QueueOption? option = null, bool? radioMode = null, JsonElement? startItem = null, string? sortBy = null, bool? startFromBeginning = null, bool? shuffle = null, SortField? sortField = null, SortDirection? sortDirection = null, double? startPosition = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPlayMedia);
        m.AddRequired("queue_id", queueId);
        m.Add("media", media);
        m.AddValue("option", option, MusicAssistantJsonContext.Default.QueueOption);
        m.Add("radio_mode", radioMode);
        m.Add("start_item", startItem);
        m.Add("sort_by", sortBy);
        m.Add("start_from_beginning", startFromBeginning);
        m.Add("shuffle", shuffle);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("start_position", startPosition);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Toggle play/pause on given playerqueue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPlayPauseAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPlayPause);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle PREVIOUS TRACK command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesPreviousAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesPrevious);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Configure repeat setting on the queue. A queue in dynamic mode does not repeat and refuses a change.</summary>
    [ToRpc]
    public static async Task PlayerQueuesRepeatAsync(this MusicAssistantClientWs c, string queueId, RepeatMode repeatMode, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesRepeat);
        m.AddRequired("queue_id", queueId);
        m.Add("repeat_mode", repeatMode, MusicAssistantJsonContext.Default.RepeatMode);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle RESUME command for given queue. The current item plays on from where it was left; a queue that played to its end starts over from its first item.</summary>
    [ToRpc]
    public static async Task PlayerQueuesResumeAsync(this MusicAssistantClientWs c, string queueId, bool? fadeIn = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesResume);
        m.AddRequired("queue_id", queueId);
        m.Add("fade_in", fadeIn);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save the current queue items as a new playlist.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> PlayerQueuesSaveAsPlaylistAsync(this MusicAssistantClientWs c, string queueId, string name, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesSaveAsPlaylist);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("name", name);
        m.Add("user", user);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SEEK command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesSeekAsync(this MusicAssistantClientWs c, string queueId, int? position = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesSeek);
        m.AddRequired("queue_id", queueId);
        m.Add("position", position);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set the playback speed for the given queue item. Variable playback speed is supported only for audiobooks and podcast episodes. If queue_item_id is not provided, the speed will be set for the current item in the queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesSetPlaybackSpeedAsync(this MusicAssistantClientWs c, string queueId, double speed, string? queueItemId = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesSetPlaybackSpeed);
        m.AddRequired("queue_id", queueId);
        m.Add("speed", speed);
        m.Add("queue_item_id", queueItemId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Configure shuffle setting on the queue. A queue in dynamic mode is always shuffled and refuses a change.</summary>
    [ToRpc]
    public static async Task PlayerQueuesShuffleAsync(this MusicAssistantClientWs c, string queueId, bool shuffleEnabled, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesShuffle);
        m.AddRequired("queue_id", queueId);
        m.Add("shuffle_enabled", shuffleEnabled);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SKIP command for given queue. Quick repeated presses add up into a single jump.</summary>
    [ToRpc]
    public static async Task PlayerQueuesSkipAsync(this MusicAssistantClientWs c, string queueId, int? seconds = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesSkip);
        m.AddRequired("queue_id", queueId);
        m.Add("seconds", seconds);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle STOP command for given queue.</summary>
    [ToRpc]
    public static async Task PlayerQueuesStopAsync(this MusicAssistantClientWs c, string queueId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesStop);
        m.AddRequired("queue_id", queueId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Transfer queue to another queue. The target takes over the items, position and play settings of the source, which is stopped and cleared.</summary>
    [ToRpc]
    public static async Task PlayerQueuesTransferAsync(this MusicAssistantClientWs c, string sourceQueueId, string targetQueueId, bool? autoPlay = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayerQueuesTransfer);
        m.AddRequired("source_queue_id", sourceQueueId);
        m.AddRequired("target_queue_id", targetQueueId);
        m.Add("auto_play", autoPlay);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

}
