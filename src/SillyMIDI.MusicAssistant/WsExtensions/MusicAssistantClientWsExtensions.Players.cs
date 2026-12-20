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
    /// <summary>Add the currently playing item/track on given player to the favorites. This tries to resolve the currently playing media to an actual media item and add that to the favorites in the library. Will raise an error if the player is not currently playing anything or if the currently playing media can not be resolved to a media item.</summary>
    [ToRpc]
    public static async Task PlayersAddCurrentlyPlayingToFavoritesAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersAddCurrentlyPlayingToFavorites);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add a speaker to a multi-channel player, on a channel of its own. The output of the speaker on the provider of the player moves into the player. A player that has no other output left is removed, with its settings and its queue.</summary>
    [ToRpc]
    public static async Task PlayersAddMultiChannelSpeakerAsync(this MusicAssistantClientWs c, string playerId, string speaker, SpeakerChannel channel, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersAddMultiChannelSpeaker);
        m.AddRequired("player_id", playerId);
        m.AddRequired("speaker", speaker);
        m.Add("channel", channel, MusicAssistantJsonContext.Default.SpeakerChannel);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return PlayerState for all players.</summary>
    [ToRpc]
    public static async Task<PlayerResponse> PlayersAllAsync(this MusicAssistantClientWs c, bool? returnUnavailable = null, bool? returnDisabled = null, string? providerFilter = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersAll);
        m.Add("return_unavailable", returnUnavailable);
        m.Add("return_disabled", returnDisabled);
        m.Add("provider_filter", providerFilter);
        return await SendAsync<PlayerResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle GROUP command for given player. Join/add the given player(id) to the given (leader) player/sync group. A player that is synced to another player is released from it first. So is a synced target player, unless it plays in a group player: that group player then takes the join. If the player can not be grouped with the target player, it is left out with a warning. NOTE: This is a convenience helper for cmd_set_members.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupAsync(this MusicAssistantClientWs c, string playerId, string targetPlayer, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroup);
        m.AddRequired("player_id", playerId);
        m.AddRequired("target_player", targetPlayer);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Join given player(s) to target player. Will add the given player(s) to the target player (sync leader or group player). This is a (deprecated) alias for cmd_set_members. :raises InsufficientPermissions: if the user may not use the target player or a child.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupManyAsync(this MusicAssistantClientWs c, string targetPlayer, List<string> childPlayerIds, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroupMany);
        m.AddRequired("target_player", targetPlayer);
        m.Add("child_player_ids", childPlayerIds, MusicAssistantJsonContext.Default.ListString);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle adjusting the overall/group volume to a playergroup (or synced players). Will set a new (overall) volume level to a group player or syncgroup.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupVolumeAsync(this MusicAssistantClientWs c, string playerId, int volumeLevel, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroupVolume);
        m.AddRequired("player_id", playerId);
        m.Add("volume_level", volumeLevel);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_DOWN command to given playergroup.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupVolumeDownAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroupVolumeDown);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle muting a playergroup (or synced players) as a whole. A group player or syncleader mutes all of its members, a synced player is redirected to its syncleader and an ungrouped player is muted on its own.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupVolumeMuteAsync(this MusicAssistantClientWs c, string playerId, bool muted, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroupVolumeMute);
        m.AddRequired("player_id", playerId);
        m.Add("muted", muted);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_UP command to given playergroup.</summary>
    [ToRpc]
    public static async Task PlayersCmdGroupVolumeUpAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdGroupVolumeUp);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle NEXT TRACK command for given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdNextAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdNext);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send PAUSE command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdPauseAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPause);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send PLAY (unpause) command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdPlayAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPlay);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle playback of an announcement on given player. Provide either a url to play or a message to speak, not both.</summary>
    [ToRpc]
    public static async Task PlayersCmdPlayAnnouncementAsync(this MusicAssistantClientWs c, string playerId, string? url = null, bool? preAnnounce = null, int? volumeLevel = null, string? preAnnounceUrl = null, string? message = null, string? ttsEngine = null, string? language = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPlayAnnouncement);
        m.AddRequired("player_id", playerId);
        m.Add("url", url);
        m.Add("pre_announce", preAnnounce);
        m.Add("volume_level", volumeLevel);
        m.Add("pre_announce_url", preAnnounceUrl);
        m.Add("message", message);
        m.Add("tts_engine", ttsEngine);
        m.Add("language", language);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Toggle play/pause on given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdPlayPauseAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPlayPause);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send POWER command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdPowerAsync(this MusicAssistantClientWs c, string playerId, bool powered, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPower);
        m.AddRequired("player_id", playerId);
        m.Add("powered", powered);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle PREVIOUS TRACK command for given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdPreviousAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdPrevious);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle REPEAT command for given player. Applies to whatever the player is playing: a live external source repeats within its own session, a source the device runs itself repeats its own content, and Music Assistant's queue repeats its own items.</summary>
    [ToRpc]
    public static async Task PlayersCmdRepeatAsync(this MusicAssistantClientWs c, string playerId, RepeatMode repeatMode, string? sourceId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdRepeat);
        m.AddRequired("player_id", playerId);
        m.Add("repeat_mode", repeatMode, MusicAssistantJsonContext.Default.RepeatMode);
        m.Add("source_id", sourceId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send RESUME command to given player. Resume (or restart) playback on the player.</summary>
    [ToRpc]
    public static async Task PlayersCmdResumeAsync(this MusicAssistantClientWs c, string playerId, string? source = null, CurrentMedia? media = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdResume);
        m.AddRequired("player_id", playerId);
        m.Add("source", source);
        m.Add("media", media, MusicAssistantJsonContext.Default.CurrentMedia);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SEEK command for given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdSeekAsync(this MusicAssistantClientWs c, string playerId, int position, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSeek);
        m.AddRequired("player_id", playerId);
        m.Add("position", position);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SELECT SOUND MODE command on given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdSelectSoundModeAsync(this MusicAssistantClientWs c, string playerId, string soundMode, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSelectSoundMode);
        m.AddRequired("player_id", playerId);
        m.AddRequired("sound_mode", soundMode);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SELECT SOURCE command on given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdSelectSourceAsync(this MusicAssistantClientWs c, string playerId, string source, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSelectSource);
        m.AddRequired("player_id", playerId);
        m.AddRequired("source", source);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Join/unjoin given player(s) to/from target player. Will add the given player(s) to the target player (sync leader or group player).</summary>
    [ToRpc]
    public static async Task PlayersCmdSetMembersAsync(this MusicAssistantClientWs c, string targetPlayer, List<string>? playerIdsToAdd = null, List<string>? playerIdsToRemove = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSetMembers);
        m.AddRequired("target_player", targetPlayer);
        m.Add("player_ids_to_add", playerIdsToAdd, MusicAssistantJsonContext.Default.ListString);
        m.Add("player_ids_to_remove", playerIdsToRemove, MusicAssistantJsonContext.Default.ListString);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SET_OPTION command on given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdSetOptionAsync(this MusicAssistantClientWs c, string playerId, string optionKey, JsonElement optionValue, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSetOption);
        m.AddRequired("player_id", playerId);
        m.AddRequired("option_key", optionKey);
        m.Add("option_value", optionValue);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SHUFFLE command for given player. Applies to whatever the player is playing: a live external source orders its own session, a source the device runs itself orders its own content, and Music Assistant's queue orders its own items.</summary>
    [ToRpc]
    public static async Task PlayersCmdShuffleAsync(this MusicAssistantClientWs c, string playerId, bool shuffleEnabled, string? sourceId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdShuffle);
        m.AddRequired("player_id", playerId);
        m.Add("shuffle_enabled", shuffleEnabled);
        m.Add("source_id", sourceId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle SKIP command for given player. Moves the playback position within the item that plays, whatever plays on the player. A forward skip stops short of the end of an item with a known duration. Quick repeated skips add up into a single jump only while the player plays its queue.</summary>
    [ToRpc]
    public static async Task PlayersCmdSkipAsync(this MusicAssistantClientWs c, string playerId, int seconds, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdSkip);
        m.AddRequired("player_id", playerId);
        m.Add("seconds", seconds);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send STOP command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdStopAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdStop);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle UNGROUP command for given player. Remove the given player from any (sync)groups it currently is synced to. On a group player, or a static member of the group player it plays in, this ends the session of that group: the group player is powered off, or stopped without power control. If the player is not currently grouped to any other player, this will silently be ignored.</summary>
    [ToRpc]
    public static async Task PlayersCmdUngroupAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdUngroup);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Handle UNGROUP command for all the given players.</summary>
    [ToRpc]
    public static async Task PlayersCmdUngroupManyAsync(this MusicAssistantClientWs c, List<string> playerIds, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdUngroupMany);
        m.Add("player_ids", playerIds, MusicAssistantJsonContext.Default.ListString);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_DOWN command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdVolumeDownAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdVolumeDown);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_MUTE command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdVolumeMuteAsync(this MusicAssistantClientWs c, string playerId, bool muted, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdVolumeMute);
        m.AddRequired("player_id", playerId);
        m.Add("muted", muted);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_SET command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdVolumeSetAsync(this MusicAssistantClientWs c, string playerId, int volumeLevel, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdVolumeSet);
        m.AddRequired("player_id", playerId);
        m.Add("volume_level", volumeLevel);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Send VOLUME_UP command to given player.</summary>
    [ToRpc]
    public static async Task PlayersCmdVolumeUpAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCmdVolumeUp);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a new (permanent) Group Player.</summary>
    [ToRpc]
    public static async Task<SinglePlayerResponse> PlayersCreateGroupPlayerAsync(this MusicAssistantClientWs c, string provider, string name, List<string> members, bool? dynamic = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCreateGroupPlayer);
        m.AddRequired("provider", provider);
        m.AddRequired("name", name);
        m.Add("members", members, MusicAssistantJsonContext.Default.ListString);
        m.Add("dynamic", dynamic);
        return await SendAsync<SinglePlayerResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Combine speakers into one new multi-channel player. The output of each speaker on the provider moves into the new player. A player that has no other output left is removed, with its settings and its queue.</summary>
    [ToRpc]
    public static async Task<SinglePlayerResponse> PlayersCreateMultiChannelPlayerAsync(this MusicAssistantClientWs c, string provider, string name, Dictionary<string, SpeakerChannel> members, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCreateMultiChannelPlayer);
        m.AddRequired("provider", provider);
        m.AddRequired("name", name);
        m.Add("members", members, MusicAssistantJsonContext.Default.DictionaryStringSpeakerChannel);
        return await SendAsync<SinglePlayerResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the track that currently plays on the given player. For a radio station, or a source that only reports artist and title, the track is looked up by name. Returns None when nothing plays or it can not be told which track plays.</summary>
    [ToRpc]
    public static async Task<TrackResponse> PlayersCurrentlyPlayingTrackAsync(this MusicAssistantClientWs c, string playerId, bool? libraryOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersCurrentlyPlayingTrack);
        m.AddRequired("player_id", playerId);
        m.Add("library_only", libraryOnly);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return PlayerState by player_id.</summary>
    [ToRpc]
    public static async Task<SinglePlayerResponse> PlayersGetAsync(this MusicAssistantClientWs c, string playerId, bool? raiseUnavailable = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersGet);
        m.AddRequired("player_id", playerId);
        m.Add("raise_unavailable", raiseUnavailable);
        return await SendAsync<SinglePlayerResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return PlayerState by name.</summary>
    [ToRpc]
    public static async Task<SinglePlayerResponse> PlayersGetByNameAsync(this MusicAssistantClientWs c, string name, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersGetByName);
        m.AddRequired("name", name);
        return await SendAsync<SinglePlayerResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Merge a player into another one: the two turn out to be one device. The player goes and its outputs move to the target player, which answers to its id from then on. A name or setting only the player that goes has is kept, its queue is dropped.</summary>
    [ToRpc]
    public static async Task PlayersMergeAsync(this MusicAssistantClientWs c, string playerId, string targetPlayer, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersMerge);
        m.AddRequired("player_id", playerId);
        m.AddRequired("target_player", targetPlayer);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the players whose speaker can go up in a new multi-channel player.</summary>
    [ToRpc]
    public static async Task<StringArrayResponse> PlayersMultiChannelCandidatesAsync(this MusicAssistantClientWs c, string provider, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersMultiChannelCandidates);
        m.AddRequired("provider", provider);
        return await SendAsync<StringArrayResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the layouts a provider combines speakers into, each with its channels in order.</summary>
    [ToRpc]
    public static async Task<DictSpeakerChannelListResponse> PlayersMultiChannelLayoutsAsync(this MusicAssistantClientWs c, string provider, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersMultiChannelLayouts);
        m.AddRequired("provider", provider);
        return await SendAsync<DictSpeakerChannelListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return PlayerControl by control_id.</summary>
    [ToRpc]
    public static async Task<PlayerControlResponse> PlayersPlayerControlAsync(this MusicAssistantClientWs c, string controlId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersPlayerControl);
        m.AddRequired("control_id", controlId);
        return await SendAsync<PlayerControlResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all registered playercontrols.</summary>
    [ToRpc]
    public static async Task<PlayerControlsResponse> PlayersPlayerControlsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersPlayerControls);
        return await SendAsync<PlayerControlsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a player for good: the player itself, its protocols, its config and its queue. A device its provider still finds comes back as a new player.</summary>
    [ToRpc]
    public static async Task PlayersRemoveAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersRemove);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a group player for good.</summary>
    [ToRpc]
    public static async Task PlayersRemoveGroupPlayerAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersRemoveGroupPlayer);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a speaker from a multi-channel player, which plays on with its other speakers. The speaker comes back as a player of its own. A speaker without which the others make up no layout stays: taking the player apart is removing the player.</summary>
    [ToRpc]
    public static async Task PlayersRemoveMultiChannelSpeakerAsync(this MusicAssistantClientWs c, string playerId, int number, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersRemoveMultiChannelSpeaker);
        m.AddRequired("player_id", playerId);
        m.Add("number", number);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove every player that is unavailable while its providers are running. A player is left alone while one of its protocols reaches its device (also one that still needs setup), while a provider of its protocols is not loaded or was loaded shortly ago and still finds its devices, and when it is disabled. Returns the ids of the players that were removed, or with dry_run of those that would be.</summary>
    [ToRpc]
    public static async Task<StringArrayResponse> PlayersRemoveUnavailableAsync(this MusicAssistantClientWs c, bool? dryRun = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersRemoveUnavailable);
        m.Add("dry_run", dryRun);
        return await SendAsync<StringArrayResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Clear the active sleep timer for the player.</summary>
    [ToRpc]
    public static async Task PlayersSleepTimerClearAsync(this MusicAssistantClientWs c, string playerId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersSleepTimerClear);
        m.AddRequired("player_id", playerId);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the active sleep timer expiry timestamp for the player.</summary>
    [ToRpc]
    public static async Task<doubleResponse> PlayersSleepTimerGetAsync(this MusicAssistantClientWs c, string playerId, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersSleepTimerGet);
        m.AddRequired("player_id", playerId);
        m.Add("user", user);
        return await SendAsync<doubleResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set a sleep timer for the player. Returns the (estimated) expiry timestamp, or None while a queue item or chapter timer waits for paused playback.</summary>
    [ToRpc]
    public static async Task<doubleResponse> PlayersSleepTimerSetAsync(this MusicAssistantClientWs c, string playerId, int? seconds = null, SleepTimerMode? mode = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersSleepTimerSet);
        m.AddRequired("player_id", playerId);
        m.Add("seconds", seconds);
        m.AddValue("mode", mode, MusicAssistantJsonContext.Default.SleepTimerMode);
        m.Add("user", user);
        return await SendAsync<doubleResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the TTS engines that can speak an announcement.</summary>
    [ToRpc]
    public static async Task<DictstringListResponse> PlayersTtsEnginesAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersTtsEngines);
        return await SendAsync<DictstringListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Take a protocol off its player and give it a player of its own. For a protocol that ended up on the player of another device. It stays on its new player, also after a restart, and is not merged back by itself; the protocols that ride on it move with it. Returns the id of the new player.</summary>
    [ToRpc]
    public static async Task<StringResponse> PlayersUnlinkProtocolAsync(this MusicAssistantClientWs c, string protocolId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.PlayersUnlinkProtocol);
        m.AddRequired("protocol_id", protocolId);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
