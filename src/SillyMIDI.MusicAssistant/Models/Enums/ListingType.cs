#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ListingType>))]
public enum ListingType
{
    Unknown,
    LibraryArtists,
    LibraryAlbums,
    LibraryTracks,
    LibraryPlaylists,
    LibraryRadios,
    LibraryAudiobooks,
    LibraryPodcasts,
    LibraryGenres,
    AlbumTracks,
    ArtistAlbums,
    ArtistTracks,
    ArtistAppearsOn,
    ArtistDiscography,
    ArtistTopTracks,
    ArtistTopAlbums,
    ArtistAudiobooks,
    SimilarArtists,
    SimilarTracks,
    TrackAlbums,
    Versions,
    PlaylistTracks,
    PodcastEpisodes,
    GenreTracks,
    GenreAlbums,
    Browse,
}
