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
    /// <summary>Add provider mapping to the given library item.</summary>
    [ToRpc]
    public static async Task MusicAddProviderMappingAsync(this MusicAssistantClientWs c, MediaType mediaType, string dbId, ProviderMapping mapping, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAddProviderMapping);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("db_id", dbId);
        m.Add("mapping", mapping, MusicAssistantJsonContext.Default.ProviderMapping);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the tracks of an album, searched, sorted and paged. The whole album is assembled from the library and the providers once and served from the cache for a while; a refresh of the album assembles it anew.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicAlbumsAlbumTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? inLibraryOnly = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, bool? favorite = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsAlbumTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("in_library_only", inLibraryOnly);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the versions of an album on all providers, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicAlbumsAlbumVersionsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsAlbumVersions);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of albums in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicAlbumsCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, List<AlbumType>? albumTypes = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsCount);
        m.Add("favorite_only", favoriteOnly);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item.</summary>
    [ToRpc]
    public static async Task<AlbumResponse> MusicAlbumsGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, bool? recursive = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("recursive", recursive);
        m.Add("user", user);
        return await SendAsync<AlbumResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<AlbumResponse> MusicAlbumsGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<AlbumResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicAlbumsGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return where each starting letter begins in the in-database albums listing. Each entry holds a letter ("A" to "Z", or "#" for anything else) and the offset of its first album in ``library_items`` for the same arguments, in listing order. Empty when sorted on anything but name or sort name, or when searching.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicAlbumsLetterIndexAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, List<AlbumType>? albumTypes = null, SortField? sortField = null, SortDirection? sortDirection = null, List<string>? reachableVia = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsLetterIndex);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get in-database albums.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicAlbumsLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, List<AlbumType>? albumTypes = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete item from the library(database).</summary>
    [ToRpc]
    public static async Task MusicAlbumsRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<AlbumResponse> MusicAlbumsUpdateAsync(this MusicAssistantClientWs c, string itemId, Album update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAlbumsUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Album);
        m.Add("overwrite", overwrite);
        return await SendAsync<AlbumResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the albums of an artist, searched, sorted and paged. For a library item, the in-library albums are returned, optionally limited to a single provider instance with the provider_filter. For a provider item, that provider's albums listing is returned (which may be empty if it is not supported), assembled once and served from the cache for a while. A music service lists the newest releases; a request for a later page (offset above 0), sorted by release date newest first, that runs past them gets the next releases from a service that pages them.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicArtistsArtistAlbumsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, List<AlbumType>? albumTypes = null, bool? favorite = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistAlbums);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        m.Add("favorite", favorite);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of albums in an artist listing.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicArtistsArtistAlbumsCountAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, List<AlbumType>? albumTypes = null, bool? favorite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistAlbumsCount);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        m.Add("favorite", favorite);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the albums an artist appears on without being an album artist. These are the albums of the artist's library tracks, newest first by default, as summary items. Only available for library artists; empty for a provider item.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicArtistsArtistAppearsOnAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistAppearsOn);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of albums an artist appears on without being an album artist.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicArtistsArtistAppearsOnCountAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistAppearsOnCount);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the audiobooks of an artist, searched, sorted and paged. Artist_type can be omitted for in-library artists.</summary>
    [ToRpc]
    public static async Task<AudiobooksResponse> MusicArtistsArtistAudiobooksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, ArtistType? artistType = null, bool? inLibraryOnly = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, string? providerFilter = null, bool? collapseCollections = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistAudiobooks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.AddValue("artist_type", artistType, MusicAssistantJsonContext.Default.ArtistType);
        m.Add("in_library_only", inLibraryOnly);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("provider_filter", providerFilter);
        m.Add("collapse_collections", collapseCollections);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AudiobooksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the tracks of an artist, searched, sorted and paged. For a library item, the in-library tracks are returned, optionally limited to a single provider instance with the provider_filter. For a provider item, that provider's tracks listing is returned (which may be empty if it is not supported), assembled once and served from the cache for a while.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicArtistsArtistTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, bool? favorite = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of tracks in an artist listing.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicArtistsArtistTracksCountAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, bool? favorite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsArtistTracksCount);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.Add("favorite", favorite);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of artists in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicArtistsCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, bool? albumArtistsOnly = null, ArtistType? artistType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsCount);
        m.Add("favorite_only", favoriteOnly);
        m.Add("album_artists_only", albumArtistsOnly);
        m.AddValue("artist_type", artistType, MusicAssistantJsonContext.Default.ArtistType);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a library artist's discography as MusicBrainz knows it, searched, sorted and paged. The albums, EPs and singles MusicBrainz lists for the artist are listed, newest first by default. The ones in the library, or found on the user's music providers before, are those albums themselves; the others are external albums known by their MusicBrainz release group id, which resolve to the user's music providers when opened or added to the library. The artist's other library albums are listed too, by their own type and year. An external album carries the copies on the user's music providers that MusicBrainz links it to.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicArtistsDiscographyAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, List<AlbumType>? albumTypes = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsDiscography);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of releases in a library artist's discography.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicArtistsDiscographyCountAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, List<AlbumType>? albumTypes = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsDiscographyCount);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.Add("album_types", albumTypes, MusicAssistantJsonContext.Default.ListAlbumType);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item. Tries to find the item in the library first, falling back to fetching directly from the provider if not found.</summary>
    [ToRpc]
    public static async Task<ArtistResponse> MusicArtistsGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<ArtistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<ArtistResponse> MusicArtistsGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<ArtistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicArtistsGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return where each starting letter begins in the in-database (album) artists listing. Each entry holds a letter ("A" to "Z", or "#" for anything else) and the offset of its first artist in ``library_items`` for the same arguments, in listing order. Empty when sorted on anything but name or sort name, or when searching.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicArtistsLetterIndexAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, bool? albumArtistsOnly = null, ArtistType? artistType = null, SortField? sortField = null, SortDirection? sortDirection = null, List<string>? reachableVia = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsLetterIndex);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("album_artists_only", albumArtistsOnly);
        m.AddValue("artist_type", artistType, MusicAssistantJsonContext.Default.ArtistType);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get all supported in-library artist types.</summary>
    [ToRpc]
    public static async Task<ArtistTypeListResponse> MusicArtistsLibraryArtistTypesAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsLibraryArtistTypes);
        return await SendAsync<ArtistTypeListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get in-database (album) artists.</summary>
    [ToRpc]
    public static async Task<ArtistsResponse> MusicArtistsLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, bool? albumArtistsOnly = null, ArtistType? artistType = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("album_artists_only", albumArtistsOnly);
        m.AddValue("artist_type", artistType, MusicAssistantJsonContext.Default.ArtistType);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<ArtistsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete record from the database.</summary>
    [ToRpc]
    public static async Task MusicArtistsRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the artists similar to an artist, searched, sorted and paged. For a library item, the similar artists of the artist's music providers are aggregated (and deduplicated), falling back to metadata providers when those have none, optionally limited to a single provider instance. For a provider item, that provider's similar artists listing is returned (may be empty if not supported). Either holds at most SIMILAR_ITEMS_LIMIT artists, assembled once and served from the cache for a while.</summary>
    [ToRpc]
    public static async Task<ArtistsResponse> MusicArtistsSimilarArtistsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, int? limit = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsSimilarArtists);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("limit", limit);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<ArtistsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the top/featured albums of an artist, searched, sorted and paged. For a library item, the top albums of all the artist's providers are aggregated (and deduplicated), optionally limited to a single provider instance. For a provider item, that provider's top albums listing is returned (may be empty if not supported). Either is assembled once and served from the cache for a while.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicArtistsTopAlbumsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsTopAlbums);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the top/featured tracks of an artist, searched, sorted and paged. For a library item, the top tracks of the artist's music providers are aggregated (and deduplicated), falling back to metadata providers when those have none, optionally limited to a single provider instance. For a provider item, that provider's top tracks listing is returned (may be empty if not supported). Either is assembled once and served from the cache for a while.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicArtistsTopTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? providerFilter = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsTopTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("provider_filter", providerFilter);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<ArtistResponse> MusicArtistsUpdateAsync(this MusicAssistantClientWs c, string itemId, Artist update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicArtistsUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Artist);
        m.Add("overwrite", overwrite);
        return await SendAsync<ArtistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the versions of an audiobook on all providers, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<AudiobooksResponse> MusicAudiobooksAudiobookVersionsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksAudiobookVersions);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AudiobooksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of items in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicAudiobooksCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item. Tries to find the item in the library first, falling back to fetching directly from the provider if not found.</summary>
    [ToRpc]
    public static async Task<AudiobookResponse> MusicAudiobooksGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<AudiobookResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<AudiobookResponse> MusicAudiobooksGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<AudiobookResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicAudiobooksGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get in-database audiobooks.</summary>
    [ToRpc]
    public static async Task<AudiobooksResponse> MusicAudiobooksLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, bool? collapseCollections = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("collapse_collections", collapseCollections);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<AudiobooksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete item from the library(database).</summary>
    [ToRpc]
    public static async Task MusicAudiobooksRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<AudiobookResponse> MusicAudiobooksUpdateAsync(this MusicAssistantClientWs c, string itemId, Audiobook update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicAudiobooksUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Audiobook);
        m.Add("overwrite", overwrite);
        return await SendAsync<AudiobookResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the user's bookmarks of an audiobook or podcast episode, per copy the user may see.</summary>
    [ToRpc]
    public static async Task<MediaItemBookmarkListResponse> MusicBookmarksAsync(this MusicAssistantClientWs c, MediaType mediaType, string itemId, string providerInstanceIdOrDomain, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicBookmarks);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("user", user);
        return await SendAsync<MediaItemBookmarkListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Browse Music providers, searched, sorted and paged. A provider's standard library folders are read a page at a time from the library, and a streaming provider's other folders are browsed once and served from the cache for a while. The entry that leads back up a level always comes first.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicBrowseAsync(this MusicAssistantClientWs c, string? path = null, string? playerId = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicBrowse);
        m.Add("path", path);
        m.Add("player_id", playerId);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add an item to the favorites.</summary>
    [ToRpc]
    public static async Task MusicFavoritesAddItemAsync(this MusicAssistantClientWs c, JsonElement item, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicFavoritesAddItem);
        m.Add("item", item);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove (library) item from the favorites.</summary>
    [ToRpc]
    public static async Task MusicFavoritesRemoveItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string libraryItemId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicFavoritesRemoveItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("library_item_id", libraryItemId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set the calling user's like, dislike or unset on a media item.</summary>
    [ToRpc]
    public static async Task MusicFavoritesSetItemAsync(this MusicAssistantClientWs c, JsonElement item, bool favorite, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicFavoritesSetItem);
        m.Add("item", item);
        m.Add("favorite", favorite);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add item to library and return the new (or updated) database item.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresAddAsync(this MusicAssistantClientWs c, Genre item, bool? overwriteExisting = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresAdd);
        m.Add("item", item, MusicAssistantJsonContext.Default.Genre);
        m.Add("overwrite_existing", overwriteExisting);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add an alias string to a genre.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresAddAliasAsync(this MusicAssistantClientWs c, string genreId, string alias, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresAddAlias);
        m.AddRequired("genre_id", genreId);
        m.AddRequired("alias", alias);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Map a media item to a genre.</summary>
    [ToRpc]
    public static async Task MusicGenresAddMediaMappingAsync(this MusicAssistantClientWs c, string genreId, MediaType mediaType, string mediaId, string? alias = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresAddMediaMapping);
        m.AddRequired("genre_id", genreId);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        m.Add("alias", alias);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the albums mapped to a genre, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicGenresAlbumsAsync(this MusicAssistantClientWs c, string itemId, int? limit = null, int? offset = null, string? orderBy = null, SortField? sortField = null, SortDirection? sortDirection = null, string? search = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresAlbums);
        m.AddRequired("item_id", itemId);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("search", search);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of genres the default genre listing shows. Never restricted by the current user's provider filter.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicGenresCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Permanently exclude a genre from being mapped to a media item. Records the exclusion so the scanner will never re-add this mapping. Any existing mapping for this genre/media pair is removed immediately.</summary>
    [ToRpc]
    public static async Task MusicGenresExcludeGenreFromMediaItemAsync(this MusicAssistantClientWs c, string genreId, MediaType mediaType, string mediaId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresExcludeGenreFromMediaItem);
        m.AddRequired("genre_id", genreId);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all genres excluded from a given media item.</summary>
    [ToRpc]
    public static async Task<GenresResponse> MusicGenresGenreExclusionsForMediaItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string mediaId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGenreExclusionsForMediaItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        return await SendAsync<GenresResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all genres mapped to a given media item.</summary>
    [ToRpc]
    public static async Task<GenresResponse> MusicGenresGenresForMediaItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string mediaId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGenresForMediaItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        return await SendAsync<GenresResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item. Tries to find the item in the library first, falling back to fetching directly from the provider if not found.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicGenresGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all globally excluded genres.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicGenresGlobalExclusionsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresGlobalExclusions);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get genres in the library.</summary>
    [ToRpc]
    public static async Task<GenresResponse> MusicGenresLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, bool? hideEmpty = null, MediaType? mediaType = null, string? contentType = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("hide_empty", hideEmpty);
        m.AddValue("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.Add("content_type", contentType);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<GenresResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return media item counts per media type for each requested genre.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicGenresMediaCountsAsync(this MusicAssistantClientWs c, List<string> genreIds, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresMediaCounts);
        m.Add("genre_ids", genreIds, MusicAssistantJsonContext.Default.ListString);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Merge one or more genres into a target genre. Transfers all aliases and media mappings from the source genres to the target, then deletes the source genres. Aliases and mappings are deduplicated so no duplicates are created on the target.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresMergeAsync(this MusicAssistantClientWs c, JsonElement genreIds, string targetGenreId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresMerge);
        m.Add("genre_ids", genreIds);
        m.AddRequired("target_genre_id", targetGenreId);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return overview rows for a genre (all media types).</summary>
    [ToRpc]
    public static async Task<GenreOverviewResponse> MusicGenresOverviewAsync(this MusicAssistantClientWs c, string itemId, string? providerInstanceIdOrDomain = null, int? limit = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresOverview);
        m.AddRequired("item_id", itemId);
        m.Add("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("limit", limit);
        return await SendAsync<GenreOverviewResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Promote an alias to become a standalone genre. Every genre that claimed the alias loses it, and all media mapped via the alias is moved to the new genre.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresPromoteAliasAsync(this MusicAssistantClientWs c, string genreId, string alias, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresPromoteAlias);
        m.AddRequired("genre_id", genreId);
        m.AddRequired("alias", alias);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete genre record from the database.</summary>
    [ToRpc]
    public static async Task MusicGenresRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, bool? excludeGlobally = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        m.Add("exclude_globally", excludeGlobally);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove an alias string from a genre.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresRemoveAliasAsync(this MusicAssistantClientWs c, string genreId, string alias, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemoveAlias);
        m.AddRequired("genre_id", genreId);
        m.AddRequired("alias", alias);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a genre exclusion, allowing the scanner to re-map it on the next run.</summary>
    [ToRpc]
    public static async Task MusicGenresRemoveGenreExclusionAsync(this MusicAssistantClientWs c, string genreId, MediaType mediaType, string mediaId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemoveGenreExclusion);
        m.AddRequired("genre_id", genreId);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lift a global genre exclusion, making the genre visible and scannable again.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresRemoveGlobalExclusionAsync(this MusicAssistantClientWs c, int genreId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemoveGlobalExclusion);
        m.Add("genre_id", genreId);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove the custom thumb image of a genre. Restores the builtin genre icon when one exists. A no-op when the genre has no custom thumb.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresRemoveImageAsync(this MusicAssistantClientWs c, string itemId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemoveImage);
        m.AddRequired("item_id", itemId);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a media item mapping from a genre. If the mapping was derived (propagated from child tracks), an exclusion is automatically inserted so the next propagation scan does not re-derive it.</summary>
    [ToRpc]
    public static async Task MusicGenresRemoveMediaMappingAsync(this MusicAssistantClientWs c, string genreId, MediaType mediaType, string mediaId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRemoveMediaMapping);
        m.AddRequired("genre_id", genreId);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("media_id", mediaId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Restore default genres for one or every taxonomy (music, podcast, audiobook).</summary>
    [ToRpc]
    public static async Task<GenresResponse> MusicGenresRestoreDefaultsAsync(this MusicAssistantClientWs c, bool? fullRestore = null, string? contentType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresRestoreDefaults);
        m.Add("full_restore", fullRestore);
        m.Add("content_type", contentType);
        return await SendAsync<GenresResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Manually trigger a genre mapping scan (admin only).</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicGenresScanMappingsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresScanMappings);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get status of the genre mapping background scanner.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicGenresScannerStatusAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresScannerStatus);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set a custom thumb image for a genre from base64 encoded image data. Replaces any existing thumb of the genre. PNG, JPEG, WebP, GIF or BMP is accepted.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresSetImageAsync(this MusicAssistantClientWs c, string itemId, string data, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresSetImage);
        m.AddRequired("item_id", itemId);
        m.AddRequired("data", data);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the tracks mapped to a genre, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<TrackListResponse> MusicGenresTracksAsync(this MusicAssistantClientWs c, string itemId, int? limit = null, int? offset = null, string? orderBy = null, SortField? sortField = null, SortDirection? sortDirection = null, string? search = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresTracks);
        m.AddRequired("item_id", itemId);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("search", search);
        m.Add("random_seed", randomSeed);
        return await SendAsync<TrackListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<GenreResponse> MusicGenresUpdateAsync(this MusicAssistantClientWs c, string itemId, Genre update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGenresUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Genre);
        m.Add("overwrite", overwrite);
        return await SendAsync<GenreResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the library item for the given provider item, if present on the user's sources.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicGetLibraryItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string itemId, string providerInstanceIdOrDomain, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicGetLibraryItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a list of the Audiobooks and PodcastEpisodes that are in progress.</summary>
    [ToRpc]
    public static async Task<ItemMappingListResponse> MusicInProgressItemsAsync(this MusicAssistantClientWs c, int? limit = null, bool? allUsers = null, List<string>? providers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicInProgressItems);
        m.Add("limit", limit);
        m.Add("all_users", allUsers);
        m.Add("providers", providers, MusicAssistantJsonContext.Default.ListString);
        return await SendAsync<ItemMappingListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get single music item by id and media type.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Try to find a media item (such as a playlist) by name.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicItemByNameAsync(this MusicAssistantClientWs c, string name, string? artist = null, string? album = null, MediaType? mediaType = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicItemByName);
        m.AddRequired("name", name);
        m.Add("artist", artist);
        m.Add("album", album);
        m.AddValue("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Fetch MediaItem by uri.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicItemByUriAsync(this MusicAssistantClientWs c, string uri, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicItemByUri);
        m.AddRequired("uri", uri);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add item (uri or mediaitem) to the library.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicLibraryAddItemAsync(this MusicAssistantClientWs c, JsonElement item, bool? overwriteExisting = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicLibraryAddItem);
        m.Add("item", item);
        m.Add("overwrite_existing", overwriteExisting);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove item from the library. Destructive! Will remove the item and all dependants.</summary>
    [ToRpc]
    public static async Task MusicLibraryRemoveItemAsync(this MusicAssistantClientWs c, MediaType mediaType, string libraryItemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicLibraryRemoveItem);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("library_item_id", libraryItemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the live sources the calling user can start, and the inputs a player can switch to. Each entry carries its own name and the player it belongs to, None for a source that belongs to no player. A live source is listed by its uri, which plays it on any player; an input by its id in the source list of the player.</summary>
    [ToRpc]
    public static async Task<SourceListListResponse> MusicLiveSourcesAsync(this MusicAssistantClientWs c, string? playerId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicLiveSources);
        m.Add("player_id", playerId);
        return await SendAsync<SourceListListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Mark item as played in playlog.</summary>
    [ToRpc]
    public static async Task MusicMarkPlayedAsync(this MusicAssistantClientWs c, JsonElement mediaItem, bool? fullyPlayed = null, int? secondsPlayed = null, bool? isPlaying = null, string? userid = null, string? queueId = null, bool? userInitiated = null, List<string>? skipArtistIds = null, double? playbackSpeed = null, string? providerInstanceId = null, int? progressTimestamp = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicMarkPlayed);
        m.Add("media_item", mediaItem);
        m.Add("fully_played", fullyPlayed);
        m.Add("seconds_played", secondsPlayed);
        m.Add("is_playing", isPlaying);
        m.Add("userid", userid);
        m.Add("queue_id", queueId);
        m.Add("user_initiated", userInitiated);
        m.Add("skip_artist_ids", skipArtistIds, MusicAssistantJsonContext.Default.ListString);
        m.Add("playback_speed", playbackSpeed);
        m.Add("provider_instance_id", providerInstanceId);
        m.Add("progress_timestamp", progressTimestamp);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Mark item as unplayed in playlog.</summary>
    [ToRpc]
    public static async Task MusicMarkUnplayedAsync(this MusicAssistantClientWs c, JsonElement mediaItem, string? userid = null, string? providerInstanceId = null, int? progressTimestamp = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicMarkUnplayed);
        m.Add("media_item", mediaItem);
        m.Add("userid", userid);
        m.Add("provider_instance_id", providerInstanceId);
        m.Add("progress_timestamp", progressTimestamp);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Search for mappings on all providers for the given library item.</summary>
    [ToRpc]
    public static async Task MusicMatchProvidersAsync(this MusicAssistantClientWs c, MediaType mediaType, string dbId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicMatchProviders);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("db_id", dbId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queue adding items to a playlist.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> MusicPlaylistsAddPlaylistTracksAsync(this MusicAssistantClientWs c, string dbPlaylistId, List<string> uris, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsAddPlaylistTracks);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("uris", uris, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of items in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicPlaylistsCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a playlist on an available provider.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsCreatePlaylistAsync(this MusicAssistantClientWs c, string name, List<MediaType>? mediaTypes = null, string? providerInstanceOrDomain = null, bool? strictProviderInstance = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsCreatePlaylist);
        m.AddRequired("name", name);
        m.Add("media_types", mediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        m.Add("provider_instance_or_domain", providerInstanceOrDomain);
        m.Add("strict_provider_instance", strictProviderInstance);
        m.Add("user", user);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Export a playlist to M3U8 format.</summary>
    [ToRpc]
    public static async Task<StringResponse> MusicPlaylistsExportPlaylistAsync(this MusicAssistantClientWs c, string dbPlaylistId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsExportPlaylist);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single playlist.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicPlaylistsGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Import a playlist from M3U8 format. Creates a builtin playlist from the supplied M3U data. When matching is enabled, entries confirmed missing are matched in a background task.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsImportPlaylistAsync(this MusicAssistantClientWs c, string m3uData, bool? libraryMatching = null, List<string>? matchProviders = null, PlaylistMatchPolicy? matchPolicy = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsImportPlaylist);
        m.AddRequired("m3u_data", m3uData);
        m.Add("library_matching", libraryMatching);
        m.Add("match_providers", matchProviders, MusicAssistantJsonContext.Default.ListString);
        m.AddValue("match_policy", matchPolicy, MusicAssistantJsonContext.Default.PlaylistMatchPolicy);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the library items for this mediatype.</summary>
    [ToRpc]
    public static async Task<PlaylistsResponse> MusicPlaylistsLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, bool? collapseCollections = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("collapse_collections", collapseCollections);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<PlaylistsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queue copying a playlist to another provider or Music Assistant.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> MusicPlaylistsMigratePlaylistAsync(this MusicAssistantClientWs c, string dbPlaylistId, string? destinationProvider = null, string? name = null, PlaylistMatchPolicy? matchPolicy = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsMigratePlaylist);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("destination_provider", destinationProvider);
        m.Add("name", name);
        m.AddValue("match_policy", matchPolicy, MusicAssistantJsonContext.Default.PlaylistMatchPolicy);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Move one item of a playlist to another position. Returns once the provider holds the new order, so the caller can reload the playlist.</summary>
    [ToRpc]
    public static async Task MusicPlaylistsMovePlaylistTrackAsync(this MusicAssistantClientWs c, string dbPlaylistId, int fromPosition, int toPosition, string? uri = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsMovePlaylistTrack);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("from_position", fromPosition);
        m.Add("to_position", toPosition);
        m.Add("uri", uri);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Move items of a playlist as one block to another position. The moved items keep their order. Returns once the provider holds the new order, so the caller can reload the playlist. When the move fails part way, the playlist is still read back and announced, so a reload shows the order the provider holds.</summary>
    [ToRpc]
    public static async Task MusicPlaylistsMovePlaylistTracksAsync(this MusicAssistantClientWs c, string dbPlaylistId, List<int> positions, int? toPosition = null, List<string>? uris = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsMovePlaylistTracks);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("positions", positions, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("to_position", toPosition);
        m.Add("uris", uris, MusicAssistantJsonContext.Default.ListString);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the items of a playlist, searched, sorted and paged. The whole playlist is fetched from its provider once and served from the cache for a while. A dynamic playlist, and a playlist Music Assistant composes itself, is fetched anew on every request.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicPlaylistsPlaylistTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? forceRefresh = null, bool? allowDynamicTracks = null, bool? strictProviderInstance = null, bool? favorite = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsPlaylistTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("force_refresh", forceRefresh);
        m.Add("allow_dynamic_tracks", allowDynamicTracks);
        m.Add("strict_provider_instance", strictProviderInstance);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete library record from the database.</summary>
    [ToRpc]
    public static async Task MusicPlaylistsRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queue removing items from a playlist.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> MusicPlaylistsRemovePlaylistTracksAsync(this MusicAssistantClientWs c, string dbPlaylistId, List<int> positionsToRemove, List<string>? uris = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsRemovePlaylistTracks);
        m.AddRequired("db_playlist_id", dbPlaylistId);
        m.Add("positions_to_remove", positionsToRemove, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("uris", uris, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set who owns a Music Assistant playlist, who may see it and who may edit it. A caller with the library.manage scope may set this for any playlist; any other caller may only change the sharing of a playlist it owns. The owner and the users on the share list keep their place while their account is disabled.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsSetAccessAsync(this MusicAssistantClientWs c, string itemId, ProviderSharing sharing, string? owner = null, List<string>? sharedUsers = null, bool? collaborative = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsSetAccess);
        m.AddRequired("item_id", itemId);
        m.Add("sharing", sharing, MusicAssistantJsonContext.Default.ProviderSharing);
        m.Add("owner", owner);
        m.Add("shared_users", sharedUsers, MusicAssistantJsonContext.Default.ListString);
        m.Add("collaborative", collaborative);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update a library playlist. A caller with the library.manage scope may change any playlist. Any other user may only change the name and image of an editable Music Assistant playlist that it owns or that has no owner.</summary>
    [ToRpc]
    public static async Task<PlaylistResponse> MusicPlaylistsUpdateAsync(this MusicAssistantClientWs c, string itemId, Playlist update, bool? overwrite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPlaylistsUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Playlist);
        m.Add("overwrite", overwrite);
        m.Add("user", user);
        return await SendAsync<PlaylistResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of items in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicPodcastsCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item. Tries to find the item in the library first, falling back to fetching directly from the provider if not found.</summary>
    [ToRpc]
    public static async Task<PodcastResponse> MusicPodcastsGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<PodcastResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<PodcastResponse> MusicPodcastsGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<PodcastResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicPodcastsGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get in-database podcasts.</summary>
    [ToRpc]
    public static async Task<PodcastsResponse> MusicPodcastsLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<PodcastsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return single podcast episode by the given provider podcast id.</summary>
    [ToRpc]
    public static async Task<PodcastEpisodeResponse> MusicPodcastsPodcastEpisodeAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsPodcastEpisode);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("user", user);
        return await SendAsync<PodcastEpisodeResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a podcast episode's transcript as (readable text, timed cues). Returns (None, None) when no transcript is available for the episode.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicPodcastsPodcastEpisodeTranscriptAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsPodcastEpisodeTranscript);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the episodes of a podcast, searched, sorted and paged. The whole podcast is fetched from its provider once and served from the cache for a while; the resume position and played state are the current user's.</summary>
    [ToRpc]
    public static async Task<PodcastEpisodeListResponse> MusicPodcastsPodcastEpisodesAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? fullyPlayed = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, string? excludeItemId = null, int? randomSeed = null, bool? forceRefresh = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsPodcastEpisodes);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("fully_played", fullyPlayed);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("exclude_item_id", excludeItemId);
        m.Add("random_seed", randomSeed);
        m.Add("force_refresh", forceRefresh);
        m.Add("user", user);
        return await SendAsync<PodcastEpisodeListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the versions of a podcast on all providers, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<PodcastsResponse> MusicPodcastsPodcastVersionsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsPodcastVersions);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<PodcastsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete library record from the database.</summary>
    [ToRpc]
    public static async Task MusicPodcastsRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<PodcastResponse> MusicPodcastsUpdateAsync(this MusicAssistantClientWs c, string itemId, Podcast update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicPodcastsUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Podcast);
        m.Add("overwrite", overwrite);
        return await SendAsync<PodcastResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of items in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicRadiosCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Export all library radio stations to M3U8 format.</summary>
    [ToRpc]
    public static async Task<StringResponse> MusicRadiosExportRadiosAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosExportRadios);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item. Tries to find the item in the library first, falling back to fetching directly from the provider if not found.</summary>
    [ToRpc]
    public static async Task<RadioResponse> MusicRadiosGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("user", user);
        return await SendAsync<RadioResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<RadioResponse> MusicRadiosGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<RadioResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicRadiosGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queue importing radio stations from M3U8 format. Any station that can not be imported is reported as a failure on the returned task, and the remaining stations are still imported.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> MusicRadiosImportRadiosAsync(this MusicAssistantClientWs c, string m3uData, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosImportRadios);
        m.AddRequired("m3u_data", m3uData);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the library items for this mediatype.</summary>
    [ToRpc]
    public static async Task<RadiosResponse> MusicRadiosLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, bool? collapseCollections = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("collapse_collections", collapseCollections);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<RadiosResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the preview/listing for a tracklisted radio station, dynamic or finite.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicRadiosRadioTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosRadioTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the versions of a radio station on all providers, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<RadiosResponse> MusicRadiosRadioVersionsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosRadioVersions);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<RadiosResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete library record from the database.</summary>
    [ToRpc]
    public static async Task MusicRadiosRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<RadioResponse> MusicRadiosUpdateAsync(this MusicAssistantClientWs c, string itemId, Radio update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRadiosUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Radio);
        m.Add("overwrite", overwrite);
        return await SendAsync<RadioResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a list of the last added tracks.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicRecentlyAddedTracksAsync(this MusicAssistantClientWs c, int? limit = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRecentlyAddedTracks);
        m.Add("limit", limit);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a list of the last played items.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicRecentlyPlayedItemsAsync(this MusicAssistantClientWs c, int? limit = null, List<MediaType>? mediaTypes = null, string? userid = null, string? queueId = null, bool? fullyPlayedOnly = null, bool? userInitiatedOnly = null, int? playedAfterTimestamp = null, List<string>? providers = null, List<MediaType>? alwaysIncludeMediaTypes = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRecentlyPlayedItems);
        m.Add("limit", limit);
        m.Add("media_types", mediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        m.Add("userid", userid);
        m.Add("queue_id", queueId);
        m.Add("fully_played_only", fullyPlayedOnly);
        m.Add("user_initiated_only", userInitiatedOnly);
        m.Add("played_after_timestamp", playedAfterTimestamp);
        m.Add("providers", providers, MusicAssistantJsonContext.Default.ListString);
        m.Add("always_include_media_types", alwaysIncludeMediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get all available recommendation rows (library + providers, interleaved), without items.</summary>
    [ToRpc]
    public static async Task<RecommendationResponse> MusicRecommendationsAsync(this MusicAssistantClientWs c, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRecommendations);
        m.Add("user", user);
        return await SendAsync<RecommendationResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the items for a single recommendation row.</summary>
    [ToRpc]
    public static async Task<JsonElementListResponse> MusicRecommendationsItemsAsync(this MusicAssistantClientWs c, string provider, string itemId, List<string>? providers = null, bool? hidePlayed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRecommendationsItems);
        m.AddRequired("provider", provider);
        m.AddRequired("item_id", itemId);
        m.Add("providers", providers, MusicAssistantJsonContext.Default.ListString);
        m.Add("hide_played", hidePlayed);
        m.Add("user", user);
        return await SendAsync<JsonElementListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Try to refresh a mediaitem by requesting it's full object or search for substitutes.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicRefreshItemAsync(this MusicAssistantClientWs c, JsonElement mediaItem, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRefreshItem);
        m.Add("media_item", mediaItem);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a bookmark of the user from a copy.</summary>
    [ToRpc]
    public static async Task MusicRemoveBookmarkAsync(this MusicAssistantClientWs c, MediaType mediaType, string providerInstanceId, string providerItemId, double start, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRemoveBookmark);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("provider_instance_id", providerInstanceId);
        m.AddRequired("provider_item_id", providerItemId);
        m.Add("start", start);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove provider mapping from the given library item.</summary>
    [ToRpc]
    public static async Task MusicRemoveProviderMappingAsync(this MusicAssistantClientWs c, MediaType mediaType, string dbId, ProviderMapping mapping, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicRemoveProviderMapping);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("db_id", dbId);
        m.Add("mapping", mapping, MusicAssistantJsonContext.Default.ProviderMapping);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Perform global search for media items on all providers.</summary>
    [ToRpc]
    public static async Task<SearchResponse> MusicSearchAsync(this MusicAssistantClientWs c, string searchQuery, List<MediaType>? mediaTypes = null, int? limit = null, bool? libraryOnly = null, List<string>? providers = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicSearch);
        m.AddRequired("search_query", searchQuery);
        m.Add("media_types", mediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        m.Add("limit", limit);
        m.Add("library_only", libraryOnly);
        m.Add("providers", providers, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<SearchResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Add a bookmark of the user to a copy, or rename the one at start.</summary>
    [ToRpc]
    public static async Task MusicSetBookmarkAsync(this MusicAssistantClientWs c, MediaType mediaType, string providerInstanceId, string providerItemId, double start, string name, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicSetBookmark);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.AddRequired("provider_instance_id", providerInstanceId);
        m.AddRequired("provider_item_id", providerItemId);
        m.Add("start", start);
        m.AddRequired("name", name);
        m.Add("user", user);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the sort options a listing offers, the listing's default first.</summary>
    [ToRpc]
    public static async Task<SortOptionInfoListResponse> MusicSortOptionsAsync(this MusicAssistantClientWs c, ListingType listing, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicSortOptions);
        m.Add("listing", listing, MusicAssistantJsonContext.Default.ListingType);
        return await SendAsync<SortOptionInfoListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all sound effect items from providers supporting them.</summary>
    [ToRpc]
    public static async Task<SoundEffectsResponse> MusicSoundEffectsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicSoundEffects);
        return await SendAsync<SoundEffectsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start running the sync of (all or selected) musicproviders. media_types: only sync these media types. None for all. providers: only sync these provider instances. None for all.</summary>
    [ToRpc]
    public static async Task<BackgroundTasksResponse> MusicSyncAsync(this MusicAssistantClientWs c, List<MediaType>? mediaTypes = null, List<string>? providers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicSync);
        m.Add("media_types", mediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        m.Add("providers", providers, MusicAssistantJsonContext.Default.ListString);
        return await SendAsync<BackgroundTasksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a track by its name, optionally with artist and album.</summary>
    [ToRpc]
    public static async Task<TrackResponse> MusicTrackByNameAsync(this MusicAssistantClientWs c, string trackName, string? artistName = null, string? albumName = null, string? trackVersion = null, bool? libraryOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTrackByName);
        m.AddRequired("track_name", trackName);
        m.Add("artist_name", artistName);
        m.Add("album_name", albumName);
        m.Add("track_version", trackVersion);
        m.Add("library_only", libraryOnly);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the number of items in the library. Restricted to the providers the current user is allowed to see when that user has a provider filter set.</summary>
    [ToRpc]
    public static async Task<CountResponse> MusicTracksCountAsync(this MusicAssistantClientWs c, bool? favoriteOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksCount);
        m.Add("favorite_only", favoriteOnly);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) details for a single media item.</summary>
    [ToRpc]
    public static async Task<TrackResponse> MusicTracksGetAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? allowUpdateMetadata = null, bool? recursive = null, string? albumUri = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksGet);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("allow_update_metadata", allowUpdateMetadata);
        m.Add("recursive", recursive);
        m.Add("album_uri", albumUri);
        m.Add("user", user);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get item by external ID, querying library then active providers. An item a provider has under one of the stored_external_id_types is stored outside the library under that id, and returned as its database row.</summary>
    [ToRpc]
    public static async Task<TrackResponse> MusicTracksGetByExternalIdAsync(this MusicAssistantClientWs c, string externalId, ExternalId? externalIdType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksGetByExternalId);
        m.AddRequired("external_id", externalId);
        m.AddValue("external_id_type", externalIdType, MusicAssistantJsonContext.Default.ExternalId);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get a collection and optionally search or page its items.</summary>
    [ToRpc]
    public static async Task<MediaCollectionResponse> MusicTracksGetCollectionAsync(this MusicAssistantClientWs c, string itemId, string? search = null, int? limit = null, int? offset = null, bool? favorite = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksGetCollection);
        m.AddRequired("item_id", itemId);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("favorite", favorite);
        m.Add("user", user);
        return await SendAsync<MediaCollectionResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return where each starting letter begins in the in-database tracks listing. Each entry holds a letter ("A" to "Z", or "#" for anything else) and the offset of its first track in ``library_items`` for the same arguments, in listing order. Empty when sorted on anything but name or sort name, or when searching.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> MusicTracksLetterIndexAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, bool? @explicit = null, SortField? sortField = null, SortDirection? sortDirection = null, List<string>? reachableVia = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksLetterIndex);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("explicit", @explicit);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("user", user);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get in-database tracks.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicTracksLibraryItemsAsync(this MusicAssistantClientWs c, bool? favorite = null, string? search = null, int? limit = null, int? offset = null, string? orderBy = null, List<string>? provider = null, List<int>? genre = null, bool? playedOnly = null, bool? @explicit = null, SortField? sortField = null, SortDirection? sortDirection = null, bool? summary = null, List<string>? reachableVia = null, int? randomSeed = null, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksLibraryItems);
        m.Add("favorite", favorite);
        m.Add("search", search);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("order_by", orderBy);
        m.Add("provider", provider, MusicAssistantJsonContext.Default.ListString);
        m.Add("genre", genre, MusicAssistantJsonContext.Default.ListInt32);
        m.Add("played_only", playedOnly);
        m.Add("explicit", @explicit);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("summary", summary);
        m.Add("reachable_via", reachableVia, MusicAssistantJsonContext.Default.ListString);
        m.Add("random_seed", randomSeed);
        m.Add("user", user);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return url to short preview sample.</summary>
    [ToRpc]
    public static async Task<StringResponse> MusicTracksPreviewAsync(this MusicAssistantClientWs c, string providerInstanceIdOrDomain, string itemId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksPreview);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.AddRequired("item_id", itemId);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete record from the database.</summary>
    [ToRpc]
    public static async Task MusicTracksRemoveAsync(this MusicAssistantClientWs c, string itemId, bool? recursive = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksRemove);
        m.AddRequired("item_id", itemId);
        m.Add("recursive", recursive);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the tracks similar to a track, searched, sorted and paged. The listing holds at most SIMILAR_ITEMS_LIMIT tracks, from the first provider to answer. Asked without a lookup or preferred providers, it is assembled once and served from the cache for a while.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicTracksSimilarTracksAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, int? limit = null, bool? allowLookup = null, List<string>? preferredProviderInstances = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksSimilarTracks);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("limit", limit);
        m.Add("allow_lookup", allowLookup);
        m.Add("preferred_provider_instances", preferredProviderInstances, MusicAssistantJsonContext.Default.ListString);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the albums a track appears on, searched, sorted and paged. The albums are found through a search on the library and all providers, whose results the search keeps for a while.</summary>
    [ToRpc]
    public static async Task<AlbumsResponse> MusicTracksTrackAlbumsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, bool? inLibraryOnly = null, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksTrackAlbums);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("in_library_only", inLibraryOnly);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<AlbumsResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the versions of a track on all providers, searched, sorted and paged.</summary>
    [ToRpc]
    public static async Task<TracksResponse> MusicTracksTrackVersionsAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, string? search = null, SortField? sortField = null, SortDirection? sortDirection = null, int? limit = null, int? offset = null, int? randomSeed = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksTrackVersions);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        m.Add("search", search);
        m.AddValue("sort_field", sortField, MusicAssistantJsonContext.Default.SortField);
        m.AddValue("sort_direction", sortDirection, MusicAssistantJsonContext.Default.SortDirection);
        m.Add("limit", limit);
        m.Add("offset", offset);
        m.Add("random_seed", randomSeed);
        return await SendAsync<TracksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update existing library record in the library database.</summary>
    [ToRpc]
    public static async Task<TrackResponse> MusicTracksUpdateAsync(this MusicAssistantClientWs c, string itemId, Track update, bool? overwrite = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicTracksUpdate);
        m.AddRequired("item_id", itemId);
        m.Add("update", update, MusicAssistantJsonContext.Default.Track);
        m.Add("overwrite", overwrite);
        return await SendAsync<TrackResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Verify whether a uri points to a valid, accessible item.</summary>
    [ToRpc]
    public static async Task<BooleanResponse> MusicVerifyItemUriAsync(this MusicAssistantClientWs c, string uri, string? user = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.MusicVerifyItemUri);
        m.AddRequired("uri", uri);
        m.Add("user", user);
        return await SendAsync<BooleanResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
