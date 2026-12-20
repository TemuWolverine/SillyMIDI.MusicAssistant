using System.Text.Json;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Enums;
using SillyMIDI.MusicAssistant.RpcExtensions;
using SillyMIDI.MusicAssistant.WsExtensions;

namespace SillyMIDI.MusicAssistant.Helpers;

/// <summary>
/// High-level, ergonomic .NET convenience helpers over the Music Assistant WebSocket and RPC clients.
/// Provides player name-or-ID resolution, unified playback/volume/options control, URI/search playback,
/// queue snapshots, grouping, favorites aggregation, and playlist helpers.
/// </summary>
public static class MusicAssistantClientConvenienceExtensions
{
    private static PlayMode ToPlayMode(PlayMode mode) => mode == PlayMode.Unknown ? PlayMode.Replace : mode;

    private static QueueOption ToQueueOption(PlayMode mode) => ToPlayMode(mode) switch
    {
        PlayMode.Play => QueueOption.Play,
        PlayMode.Replace => QueueOption.Replace,
        PlayMode.Next => QueueOption.Next,
        PlayMode.ReplaceNext => QueueOption.ReplaceNext,
        PlayMode.Add => QueueOption.Add,
        _ => QueueOption.Replace
    };

    private static Player? MatchPlayer(IReadOnlyList<Player> players, string nameOrId)
    {
        var trimmed = nameOrId.Trim();
        return players.FirstOrDefault(p => string.Equals(p.PlayerId, trimmed, StringComparison.OrdinalIgnoreCase))
            ?? players.FirstOrDefault(p => string.Equals(p.Name, trimmed, StringComparison.OrdinalIgnoreCase))
            ?? players.FirstOrDefault(p => string.Equals(p.DisplayName, trimmed, StringComparison.OrdinalIgnoreCase));
    }

    private static Player RequirePlayer(IReadOnlyList<Player> players, string nameOrId)
        => MatchPlayer(players, nameOrId)
           ?? throw new MusicAssistantException($"No player found matching '{nameOrId}'.");

    private static string? PickFirstMatchingUri(Search search, MediaType? mediaType)
    {
        if (mediaType is null or MediaType.Unknown)
        {
            return search.Tracks?.FirstOrDefault()?.Uri
                ?? search.Albums?.FirstOrDefault()?.Uri
                ?? search.Artists?.FirstOrDefault()?.Uri
                ?? search.Playlists?.FirstOrDefault()?.Uri
                ?? search.Radio?.FirstOrDefault()?.Uri
                ?? search.Podcasts?.FirstOrDefault()?.Uri
                ?? search.Audiobooks?.FirstOrDefault()?.Uri;
        }

        return mediaType switch
        {
            MediaType.Track => search.Tracks?.FirstOrDefault()?.Uri,
            MediaType.Album => search.Albums?.FirstOrDefault()?.Uri,
            MediaType.Artist => search.Artists?.FirstOrDefault()?.Uri,
            MediaType.Playlist => search.Playlists?.FirstOrDefault()?.Uri,
            MediaType.Radio => search.Radio?.FirstOrDefault()?.Uri,
            MediaType.Podcast => search.Podcasts?.FirstOrDefault()?.Uri,
            MediaType.Audiobook => search.Audiobooks?.FirstOrDefault()?.Uri,
            _ => null
        };
    }

    private static JsonElement SerializeUriArray(IEnumerable<string> uris)
        => JsonSerializer.SerializeToElement(uris.ToList(), MusicAssistantJsonContext.Default.ListString);

    private static JsonElement SerializeString(string value)
        => JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.String);

    private static (MediaType MediaType, string ItemId) ParseFavoriteUri(string uri)
    {
        // Standard Music Assistant URI format: <provider>://<media_type>/<item_id>
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var parsed))
        {
            throw new ArgumentException($"Invalid Music Assistant media URI: '{uri}'.", nameof(uri));
        }

        var mediaTypeText = parsed.Host.ToLowerInvariant() switch
        {
            "track" or "tracks" => MediaType.Track,
            "album" or "albums" => MediaType.Album,
            "artist" or "artists" => MediaType.Artist,
            "playlist" or "playlists" => MediaType.Playlist,
            "radio" or "radios" => MediaType.Radio,
            "podcast" or "podcasts" => MediaType.Podcast,
            "audiobook" or "audiobooks" => MediaType.Audiobook,
            "genre" or "genres" => MediaType.Genre,
            _ => MediaType.Unknown
        };

        var itemId = parsed.AbsolutePath.Trim('/');
        if (mediaTypeText == MediaType.Unknown || string.IsNullOrWhiteSpace(itemId))
        {
            throw new ArgumentException($"Could not determine media type and item ID from URI '{uri}'.", nameof(uri));
        }

        return (mediaTypeText, itemId);
    }

    #region WebSocket Convenience Extensions

    /// <summary>Finds a player by exact ID or case-insensitive name/display name.</summary>
    public static async Task<Player?> FindPlayerAsync(
        this MusicAssistantClientWs c,
        string nameOrId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameOrId);
        var resp = await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return resp.Result is null ? null : MatchPlayer(resp.Result, nameOrId);
    }

    /// <summary>Sends a unified playback or power command to a player identified by name or ID.</summary>
    public static async Task ControlPlayerAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        PlayerControlCommand command,
        int? seekPositionSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerWsAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var playerId = player.PlayerId!;

        switch (command)
        {
            case PlayerControlCommand.Play:
                await c.PlayersCmdPlayAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Pause:
                await c.PlayersCmdPauseAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PlayPause:
                await c.PlayersCmdPlayPauseAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Stop:
                await c.PlayersCmdStopAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Next:
                await c.PlayersCmdNextAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Previous:
                await c.PlayersCmdPreviousAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PowerOn:
                await c.PlayersCmdPowerAsync(playerId, true, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PowerOff:
                await c.PlayersCmdPowerAsync(playerId, false, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.ClearQueue:
                var queue = await c.PlayerQueuesGetActiveQueueAsync(playerId, cancellationToken: cancellationToken).ConfigureAwait(false);
                if (queue.Result?.QueueId is { } queueId)
                {
                    await c.PlayerQueuesClearAsync(queueId, cancellationToken: cancellationToken).ConfigureAwait(false);
                }
                break;
            case PlayerControlCommand.Seek:
                var position = Math.Max(0, seekPositionSeconds ?? throw new ArgumentNullException(nameof(seekPositionSeconds), "Seek position in seconds is required for PlayerControlCommand.Seek."));
                await c.PlayersCmdSeekAsync(playerId, position, cancellationToken).ConfigureAwait(false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), command, "Unsupported player control command.");
        }
    }

    /// <summary>Sets volume (clamped to 0–100) and/or mute state on a player identified by name or ID.</summary>
    public static async Task SetVolumeAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        int? level = null,
        bool? muted = null,
        CancellationToken cancellationToken = default)
    {
        if (level is null && muted is null)
            return;

        var player = await RequirePlayerWsAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var playerId = player.PlayerId!;

        if (level.HasValue && muted.HasValue)
        {
            await Task.WhenAll(
                c.PlayersCmdVolumeSetAsync(playerId, Math.Clamp(level.Value, 0, 100), cancellationToken),
                c.PlayersCmdVolumeMuteAsync(playerId, muted.Value, cancellationToken)).ConfigureAwait(false);
        }
        else if (level.HasValue)
        {
            await c.PlayersCmdVolumeSetAsync(playerId, Math.Clamp(level.Value, 0, 100), cancellationToken).ConfigureAwait(false);
        }
        else if (muted.HasValue)
        {
            await c.PlayersCmdVolumeMuteAsync(playerId, muted.Value, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Sets shuffle and/or repeat mode on a player's active queue.</summary>
    public static async Task SetPlaybackOptionsAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        bool? shuffle = null,
        RepeatMode? repeat = null,
        CancellationToken cancellationToken = default)
    {
        if (repeat == RepeatMode.Unknown)
            throw new ArgumentException("RepeatMode.Unknown cannot be sent to the server.", nameof(repeat));

        if (shuffle is null && repeat is null)
            return;

        var player = await RequirePlayerWsAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var queue = await c.PlayerQueuesGetActiveQueueAsync(player.PlayerId!, cancellationToken: cancellationToken).ConfigureAwait(false);
        var queueId = queue.Result?.QueueId
            ?? throw new MusicAssistantException($"Player '{playerNameOrId}' does not have an active queue.");

        if (shuffle.HasValue && repeat.HasValue)
        {
            await Task.WhenAll(
                c.PlayerQueuesShuffleAsync(queueId, shuffle.Value, cancellationToken: cancellationToken),
                c.PlayerQueuesRepeatAsync(queueId, repeat.Value, cancellationToken: cancellationToken)).ConfigureAwait(false);
        }
        else if (shuffle.HasValue)
        {
            await c.PlayerQueuesShuffleAsync(queueId, shuffle.Value, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        else if (repeat.HasValue)
        {
            await c.PlayerQueuesRepeatAsync(queueId, repeat.Value, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Plays a single media URI on the specified queue or player name/ID.</summary>
    public static Task PlayAsync(
        this MusicAssistantClientWs c,
        string queueOrPlayerNameOrId,
        string mediaUri,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaUri);
        return c.PlayAsync(queueOrPlayerNameOrId, [mediaUri], mode, radioMode, cancellationToken);
    }

    /// <summary>Plays one or more media URIs on the specified queue or player name/ID.</summary>
    public static async Task PlayAsync(
        this MusicAssistantClientWs c,
        string queueOrPlayerNameOrId,
        IEnumerable<string> mediaUris,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mediaUris);
        var uriList = mediaUris.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        if (uriList.Count == 0)
            throw new ArgumentException("At least one non-empty media URI is required.", nameof(mediaUris));

        var queueId = await ResolveQueueIdWsAsync(c, queueOrPlayerNameOrId, cancellationToken).ConfigureAwait(false);
        await c.PlayerQueuesPlayMediaAsync(
            queueId,
            SerializeUriArray(uriList),
            option: ToQueueOption(mode),
            radioMode: radioMode ? true : null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Plays a <see cref="MediaItemBase"/> on the specified queue or player name/ID.</summary>
    public static Task PlayAsync(
        this MusicAssistantClientWs c,
        string queueOrPlayerNameOrId,
        MediaItemBase item,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.Uri))
            throw new ArgumentException("Media item does not have a URI.", nameof(item));

        return c.PlayAsync(queueOrPlayerNameOrId, item.Uri, mode, radioMode, cancellationToken);
    }

    /// <summary>Searches for media by query and plays the best match on the specified player.</summary>
    public static async Task PlayBySearchAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        string query,
        MediaType? mediaType = null,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        var mediaTypes = mediaType.HasValue && mediaType.Value != MediaType.Unknown
            ? new List<MediaType> { mediaType.Value }
            : null;

        var search = await c.MusicSearchAsync(query, mediaTypes: mediaTypes, limit: 10, cancellationToken: cancellationToken).ConfigureAwait(false);
        var uri = search.Result is null ? null : PickFirstMatchingUri(search.Result, mediaType);
        if (string.IsNullOrWhiteSpace(uri))
            throw new MusicAssistantException($"No matching media found for query '{query}'.");

        await c.PlayAsync(playerNameOrId, uri, mode, radioMode, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Returns the active queue state and upcoming items for a player identified by name or ID.</summary>
    public static async Task<QueueSnapshot> GetQueueSnapshotAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        int upcomingLimit = 20,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerWsAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var queueResp = await c.PlayerQueuesGetActiveQueueAsync(player.PlayerId!, cancellationToken: cancellationToken).ConfigureAwait(false);
        var queue = queueResp.Result
            ?? throw new MusicAssistantException($"Player '{playerNameOrId}' does not have an active queue.");

        var offset = queue.CurrentIndex.HasValue ? (int)Math.Max(0, queue.CurrentIndex.Value + 1) : 0;
        var itemsResp = await c.PlayerQueuesItemsAsync(queue.QueueId!, limit: Math.Clamp(upcomingLimit, 1, 50), offset: offset, cancellationToken: cancellationToken).ConfigureAwait(false);
        return new QueueSnapshot(queue, itemsResp.Result ?? []);
    }

    /// <summary>Groups one or more member players under a leader player (resolved by name or ID).</summary>
    public static async Task GroupPlayersAsync(
        this MusicAssistantClientWs c,
        string leaderNameOrId,
        IEnumerable<string> memberNamesOrIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(memberNamesOrIds);
        var allPlayers = (await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).Result ?? [];
        var leader = RequirePlayer(allPlayers, leaderNameOrId);
        var memberIds = memberNamesOrIds.Select(m => RequirePlayer(allPlayers, m).PlayerId!).Distinct(StringComparer.Ordinal).ToList();
        if (memberIds.Count == 0)
            return;

        await c.PlayersCmdGroupManyAsync(leader.PlayerId!, memberIds, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes a player (resolved by name or ID) from its current group.</summary>
    public static async Task UngroupPlayerAsync(
        this MusicAssistantClientWs c,
        string playerNameOrId,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerWsAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        await c.PlayersCmdUngroupAsync(player.PlayerId!, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Retrieves favorite library items for a specific media type or aggregated across all types.</summary>
    public static async Task<FavoritesResult> GetFavoritesAsync(
        this MusicAssistantClientWs c,
        MediaType? mediaType = null,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var clamped = Math.Clamp(limit, 1, 50);
        bool Want(MediaType t) => mediaType is null or MediaType.Unknown || mediaType == t;

        var tracksTask = Want(MediaType.Track)
            ? c.MusicTracksLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var albumsTask = Want(MediaType.Album)
            ? c.MusicAlbumsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var artistsTask = Want(MediaType.Artist)
            ? c.MusicArtistsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var playlistsTask = Want(MediaType.Playlist)
            ? c.MusicPlaylistsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var radiosTask = Want(MediaType.Radio)
            ? c.MusicRadiosLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var podcastsTask = Want(MediaType.Podcast)
            ? c.MusicPodcastsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var audiobooksTask = Want(MediaType.Audiobook)
            ? c.MusicAudiobooksLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;

        await Task.WhenAll(
            tracksTask ?? Task.CompletedTask,
            albumsTask ?? Task.CompletedTask,
            artistsTask ?? Task.CompletedTask,
            playlistsTask ?? Task.CompletedTask,
            radiosTask ?? Task.CompletedTask,
            podcastsTask ?? Task.CompletedTask,
            audiobooksTask ?? Task.CompletedTask).ConfigureAwait(false);

        return new FavoritesResult
        {
            Tracks = tracksTask?.Result.Result ?? [],
            Albums = albumsTask?.Result.Result ?? [],
            Artists = artistsTask?.Result.Result ?? [],
            Playlists = playlistsTask?.Result.Result ?? [],
            Radios = radiosTask?.Result.Result ?? [],
            Podcasts = podcastsTask?.Result.Result ?? [],
            Audiobooks = audiobooksTask?.Result.Result ?? []
        };
    }

    /// <summary>Adds an item to favorites by its URI.</summary>
    public static Task AddFavoriteAsync(this MusicAssistantClientWs c, string uri, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uri);
        return c.MusicFavoritesAddItemAsync(SerializeString(uri), cancellationToken);
    }

    /// <summary>Adds a <see cref="MediaItemBase"/> to favorites using its URI.</summary>
    public static Task AddFavoriteAsync(this MusicAssistantClientWs c, MediaItemBase item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.Uri))
            throw new ArgumentException("Media item does not have a URI.", nameof(item));
        return c.AddFavoriteAsync(item.Uri, cancellationToken);
    }

    /// <summary>Removes an item from favorites by its URI.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientWs c, string uri, CancellationToken cancellationToken = default)
    {
        var (mediaType, itemId) = ParseFavoriteUri(uri);
        return c.RemoveFavoriteAsync(mediaType, itemId, cancellationToken);
    }

    /// <summary>Removes an item from favorites by media type and library item ID.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientWs c, MediaType mediaType, string libraryItemId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryItemId);
        return c.MusicFavoritesRemoveItemAsync(mediaType, libraryItemId, cancellationToken);
    }

    /// <summary>Removes a <see cref="MediaItemBase"/> from favorites.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientWs c, MediaItemBase item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.ItemId))
            throw new ArgumentException("Media item does not have an ItemId.", nameof(item));
        return c.RemoveFavoriteAsync(item.MediaType, item.ItemId, cancellationToken);
    }

    /// <summary>Adds media URIs to a playlist resolved by ID, URI, or case-insensitive name.</summary>
    public static async Task<BackgroundTask?> AddToPlaylistAsync(
        this MusicAssistantClientWs c,
        string playlistNameOrIdOrUri,
        IEnumerable<string> uris,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(playlistNameOrIdOrUri);
        ArgumentNullException.ThrowIfNull(uris);
        var uriList = uris.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        if (uriList.Count == 0)
            throw new ArgumentException("At least one URI is required.", nameof(uris));

        var playlists = (await c.MusicPlaylistsLibraryItemsAsync(limit: 200, cancellationToken: cancellationToken).ConfigureAwait(false)).Result ?? [];
        var match = playlists.FirstOrDefault(p =>
            string.Equals(p.ItemId, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Uri, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Name, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase));

        var dbPlaylistId = match?.ItemId ?? playlistNameOrIdOrUri;
        var resp = await c.MusicPlaylistsAddPlaylistTracksAsync(dbPlaylistId, uriList, cancellationToken: cancellationToken).ConfigureAwait(false);
        return resp.Result;
    }

    private static async Task<Player> RequirePlayerWsAsync(MusicAssistantClientWs c, string nameOrId, CancellationToken cancellationToken)
    {
        var resp = await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return RequirePlayer(resp.Result ?? [], nameOrId);
    }

    private static async Task<string> ResolveQueueIdWsAsync(MusicAssistantClientWs c, string queueOrPlayerNameOrId, CancellationToken cancellationToken)
    {
        var player = await c.FindPlayerAsync(queueOrPlayerNameOrId, cancellationToken).ConfigureAwait(false);
        if (player?.PlayerId is { } playerId)
        {
            var queue = await c.PlayerQueuesGetActiveQueueAsync(playerId, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(queue.Result?.QueueId))
                return queue.Result.QueueId;
        }
        return queueOrPlayerNameOrId;
    }

    #endregion

    #region RPC Convenience Extensions

    /// <summary>Finds a player by exact ID or case-insensitive name/display name.</summary>
    public static async Task<Player?> FindPlayerAsync(
        this MusicAssistantClientRpc c,
        string nameOrId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameOrId);
        var players = await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return players is null ? null : MatchPlayer(players, nameOrId);
    }

    /// <summary>Sends a unified playback or power command to a player identified by name or ID.</summary>
    public static async Task ControlPlayerAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        PlayerControlCommand command,
        int? seekPositionSeconds = null,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerRpcAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var playerId = player.PlayerId!;

        switch (command)
        {
            case PlayerControlCommand.Play:
                await c.PlayersCmdPlayAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Pause:
                await c.PlayersCmdPauseAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PlayPause:
                await c.PlayersCmdPlayPauseAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Stop:
                await c.PlayersCmdStopAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Next:
                await c.PlayersCmdNextAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.Previous:
                await c.PlayersCmdPreviousAsync(playerId, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PowerOn:
                await c.PlayersCmdPowerAsync(playerId, true, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.PowerOff:
                await c.PlayersCmdPowerAsync(playerId, false, cancellationToken).ConfigureAwait(false);
                break;
            case PlayerControlCommand.ClearQueue:
                var queue = await c.PlayerQueuesGetActiveQueueAsync(playerId, cancellationToken: cancellationToken).ConfigureAwait(false);
                if (queue?.QueueId is { } queueId)
                {
                    await c.PlayerQueuesClearAsync(queueId, cancellationToken: cancellationToken).ConfigureAwait(false);
                }
                break;
            case PlayerControlCommand.Seek:
                var position = Math.Max(0, seekPositionSeconds ?? throw new ArgumentNullException(nameof(seekPositionSeconds), "Seek position in seconds is required for PlayerControlCommand.Seek."));
                await c.PlayersCmdSeekAsync(playerId, position, cancellationToken).ConfigureAwait(false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), command, "Unsupported player control command.");
        }
    }

    /// <summary>Sets volume (clamped to 0–100) and/or mute state on a player identified by name or ID.</summary>
    public static async Task SetVolumeAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        int? level = null,
        bool? muted = null,
        CancellationToken cancellationToken = default)
    {
        if (level is null && muted is null)
            return;

        var player = await RequirePlayerRpcAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var playerId = player.PlayerId!;

        if (level.HasValue && muted.HasValue)
        {
            await Task.WhenAll(
                c.PlayersCmdVolumeSetAsync(playerId, Math.Clamp(level.Value, 0, 100), cancellationToken),
                c.PlayersCmdVolumeMuteAsync(playerId, muted.Value, cancellationToken)).ConfigureAwait(false);
        }
        else if (level.HasValue)
        {
            await c.PlayersCmdVolumeSetAsync(playerId, Math.Clamp(level.Value, 0, 100), cancellationToken).ConfigureAwait(false);
        }
        else if (muted.HasValue)
        {
            await c.PlayersCmdVolumeMuteAsync(playerId, muted.Value, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Sets shuffle and/or repeat mode on a player's active queue.</summary>
    public static async Task SetPlaybackOptionsAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        bool? shuffle = null,
        RepeatMode? repeat = null,
        CancellationToken cancellationToken = default)
    {
        if (repeat == RepeatMode.Unknown)
            throw new ArgumentException("RepeatMode.Unknown cannot be sent to the server.", nameof(repeat));

        if (shuffle is null && repeat is null)
            return;

        var player = await RequirePlayerRpcAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var queue = await c.PlayerQueuesGetActiveQueueAsync(player.PlayerId!, cancellationToken: cancellationToken).ConfigureAwait(false);
        var queueId = queue?.QueueId
            ?? throw new MusicAssistantException($"Player '{playerNameOrId}' does not have an active queue.");

        if (shuffle.HasValue && repeat.HasValue)
        {
            await Task.WhenAll(
                c.PlayerQueuesShuffleAsync(queueId, shuffle.Value, cancellationToken: cancellationToken),
                c.PlayerQueuesRepeatAsync(queueId, repeat.Value, cancellationToken: cancellationToken)).ConfigureAwait(false);
        }
        else if (shuffle.HasValue)
        {
            await c.PlayerQueuesShuffleAsync(queueId, shuffle.Value, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        else if (repeat.HasValue)
        {
            await c.PlayerQueuesRepeatAsync(queueId, repeat.Value, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Plays a single media URI on the specified queue or player name/ID.</summary>
    public static Task PlayAsync(
        this MusicAssistantClientRpc c,
        string queueOrPlayerNameOrId,
        string mediaUri,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaUri);
        return c.PlayAsync(queueOrPlayerNameOrId, [mediaUri], mode, radioMode, cancellationToken);
    }

    /// <summary>Plays one or more media URIs on the specified queue or player name/ID.</summary>
    public static async Task PlayAsync(
        this MusicAssistantClientRpc c,
        string queueOrPlayerNameOrId,
        IEnumerable<string> mediaUris,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mediaUris);
        var uriList = mediaUris.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        if (uriList.Count == 0)
            throw new ArgumentException("At least one non-empty media URI is required.", nameof(mediaUris));

        var queueId = await ResolveQueueIdRpcAsync(c, queueOrPlayerNameOrId, cancellationToken).ConfigureAwait(false);
        await c.PlayerQueuesPlayMediaAsync(
            queueId,
            SerializeUriArray(uriList),
            option: ToQueueOption(mode),
            radioMode: radioMode ? true : null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Plays a <see cref="MediaItemBase"/> on the specified queue or player name/ID.</summary>
    public static Task PlayAsync(
        this MusicAssistantClientRpc c,
        string queueOrPlayerNameOrId,
        MediaItemBase item,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.Uri))
            throw new ArgumentException("Media item does not have a URI.", nameof(item));

        return c.PlayAsync(queueOrPlayerNameOrId, item.Uri, mode, radioMode, cancellationToken);
    }

    /// <summary>Searches for media by query and plays the best match on the specified player.</summary>
    public static async Task PlayBySearchAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        string query,
        MediaType? mediaType = null,
        PlayMode mode = PlayMode.Replace,
        bool radioMode = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        var mediaTypes = mediaType.HasValue && mediaType.Value != MediaType.Unknown
            ? new List<MediaType> { mediaType.Value }
            : null;

        var search = await c.MusicSearchAsync(query, mediaTypes: mediaTypes, limit: 10, cancellationToken: cancellationToken).ConfigureAwait(false);
        var uri = search is null ? null : PickFirstMatchingUri(search, mediaType);
        if (string.IsNullOrWhiteSpace(uri))
            throw new MusicAssistantException($"No matching media found for query '{query}'.");

        await c.PlayAsync(playerNameOrId, uri, mode, radioMode, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Returns the active queue state and upcoming items for a player identified by name or ID.</summary>
    public static async Task<QueueSnapshot> GetQueueSnapshotAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        int upcomingLimit = 20,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerRpcAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        var queue = await c.PlayerQueuesGetActiveQueueAsync(player.PlayerId!, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? throw new MusicAssistantException($"Player '{playerNameOrId}' does not have an active queue.");

        var offset = queue.CurrentIndex.HasValue ? (int)Math.Max(0, queue.CurrentIndex.Value + 1) : 0;
        var items = await c.PlayerQueuesItemsAsync(queue.QueueId!, limit: Math.Clamp(upcomingLimit, 1, 50), offset: offset, cancellationToken: cancellationToken).ConfigureAwait(false);
        return new QueueSnapshot(queue, items ?? []);
    }

    /// <summary>Groups one or more member players under a leader player (resolved by name or ID).</summary>
    public static async Task GroupPlayersAsync(
        this MusicAssistantClientRpc c,
        string leaderNameOrId,
        IEnumerable<string> memberNamesOrIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(memberNamesOrIds);
        var allPlayers = await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false) ?? [];
        var leader = RequirePlayer(allPlayers, leaderNameOrId);
        var memberIds = memberNamesOrIds.Select(m => RequirePlayer(allPlayers, m).PlayerId!).Distinct(StringComparer.Ordinal).ToList();
        if (memberIds.Count == 0)
            return;

        await c.PlayersCmdGroupManyAsync(leader.PlayerId!, memberIds, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes a player (resolved by name or ID) from its current group.</summary>
    public static async Task UngroupPlayerAsync(
        this MusicAssistantClientRpc c,
        string playerNameOrId,
        CancellationToken cancellationToken = default)
    {
        var player = await RequirePlayerRpcAsync(c, playerNameOrId, cancellationToken).ConfigureAwait(false);
        await c.PlayersCmdUngroupAsync(player.PlayerId!, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Retrieves favorite library items for a specific media type or aggregated across all types.</summary>
    public static async Task<FavoritesResult> GetFavoritesAsync(
        this MusicAssistantClientRpc c,
        MediaType? mediaType = null,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var clamped = Math.Clamp(limit, 1, 50);
        bool Want(MediaType t) => mediaType is null or MediaType.Unknown || mediaType == t;

        var tracksTask = Want(MediaType.Track)
            ? c.MusicTracksLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var albumsTask = Want(MediaType.Album)
            ? c.MusicAlbumsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var artistsTask = Want(MediaType.Artist)
            ? c.MusicArtistsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var playlistsTask = Want(MediaType.Playlist)
            ? c.MusicPlaylistsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var radiosTask = Want(MediaType.Radio)
            ? c.MusicRadiosLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var podcastsTask = Want(MediaType.Podcast)
            ? c.MusicPodcastsLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;
        var audiobooksTask = Want(MediaType.Audiobook)
            ? c.MusicAudiobooksLibraryItemsAsync(favorite: true, limit: clamped, cancellationToken: cancellationToken)
            : null;

        await Task.WhenAll(
            tracksTask ?? Task.CompletedTask,
            albumsTask ?? Task.CompletedTask,
            artistsTask ?? Task.CompletedTask,
            playlistsTask ?? Task.CompletedTask,
            radiosTask ?? Task.CompletedTask,
            podcastsTask ?? Task.CompletedTask,
            audiobooksTask ?? Task.CompletedTask).ConfigureAwait(false);

        return new FavoritesResult
        {
            Tracks = tracksTask?.Result ?? [],
            Albums = albumsTask?.Result ?? [],
            Artists = artistsTask?.Result ?? [],
            Playlists = playlistsTask?.Result ?? [],
            Radios = radiosTask?.Result ?? [],
            Podcasts = podcastsTask?.Result ?? [],
            Audiobooks = audiobooksTask?.Result ?? []
        };
    }

    /// <summary>Adds an item to favorites by its URI.</summary>
    public static Task AddFavoriteAsync(this MusicAssistantClientRpc c, string uri, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(uri);
        return c.MusicFavoritesAddItemAsync(SerializeString(uri), cancellationToken);
    }

    /// <summary>Adds a <see cref="MediaItemBase"/> to favorites using its URI.</summary>
    public static Task AddFavoriteAsync(this MusicAssistantClientRpc c, MediaItemBase item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.Uri))
            throw new ArgumentException("Media item does not have a URI.", nameof(item));
        return c.AddFavoriteAsync(item.Uri, cancellationToken);
    }

    /// <summary>Removes an item from favorites by its URI.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientRpc c, string uri, CancellationToken cancellationToken = default)
    {
        var (mediaType, itemId) = ParseFavoriteUri(uri);
        return c.RemoveFavoriteAsync(mediaType, itemId, cancellationToken);
    }

    /// <summary>Removes an item from favorites by media type and library item ID.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientRpc c, MediaType mediaType, string libraryItemId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryItemId);
        return c.MusicFavoritesRemoveItemAsync(mediaType, libraryItemId, cancellationToken);
    }

    /// <summary>Removes a <see cref="MediaItemBase"/> from favorites.</summary>
    public static Task RemoveFavoriteAsync(this MusicAssistantClientRpc c, MediaItemBase item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (string.IsNullOrWhiteSpace(item.ItemId))
            throw new ArgumentException("Media item does not have an ItemId.", nameof(item));
        return c.RemoveFavoriteAsync(item.MediaType, item.ItemId, cancellationToken);
    }

    /// <summary>Adds media URIs to a playlist resolved by ID, URI, or case-insensitive name.</summary>
    public static async Task<BackgroundTask?> AddToPlaylistAsync(
        this MusicAssistantClientRpc c,
        string playlistNameOrIdOrUri,
        IEnumerable<string> uris,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(playlistNameOrIdOrUri);
        ArgumentNullException.ThrowIfNull(uris);
        var uriList = uris.Where(u => !string.IsNullOrWhiteSpace(u)).ToList();
        if (uriList.Count == 0)
            throw new ArgumentException("At least one URI is required.", nameof(uris));

        var playlists = await c.MusicPlaylistsLibraryItemsAsync(limit: 200, cancellationToken: cancellationToken).ConfigureAwait(false) ?? [];
        var match = playlists.FirstOrDefault(p =>
            string.Equals(p.ItemId, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Uri, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(p.Name, playlistNameOrIdOrUri, StringComparison.OrdinalIgnoreCase));

        var dbPlaylistId = match?.ItemId ?? playlistNameOrIdOrUri;
        return await c.MusicPlaylistsAddPlaylistTracksAsync(dbPlaylistId, uriList, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private static async Task<Player> RequirePlayerRpcAsync(MusicAssistantClientRpc c, string nameOrId, CancellationToken cancellationToken)
    {
        var players = await c.PlayersAllAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return RequirePlayer(players ?? [], nameOrId);
    }

    private static async Task<string> ResolveQueueIdRpcAsync(MusicAssistantClientRpc c, string queueOrPlayerNameOrId, CancellationToken cancellationToken)
    {
        var player = await c.FindPlayerAsync(queueOrPlayerNameOrId, cancellationToken).ConfigureAwait(false);
        if (player?.PlayerId is { } playerId)
        {
            var queue = await c.PlayerQueuesGetActiveQueueAsync(playerId, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(queue?.QueueId))
                return queue.QueueId;
        }
        return queueOrPlayerNameOrId;
    }

    #endregion
}
