#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class MediaCollectionMetadata
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("description_language")]
    public string? DescriptionLanguage { get; set; }

    [JsonPropertyName("life_span")]
    public LifeSpan? LifeSpan { get; set; }

    [JsonPropertyName("artist_entity_type")]
    public ArtistEntityType? ArtistEntityType { get; set; }

    [JsonPropertyName("review")]
    public string? Review { get; set; }

    [JsonPropertyName("explicit")]
    public bool? Explicit { get; set; }

    [JsonPropertyName("images")]
    public List<Image>? Images { get; set; }

    [JsonPropertyName("grouping")]
    public string? Grouping { get; set; }

    [JsonPropertyName("genres")]
    public List<string>? Genres { get; set; }

    [JsonPropertyName("mood")]
    public string? Mood { get; set; }

    [JsonPropertyName("style")]
    public string? Style { get; set; }

    [JsonPropertyName("copyright")]
    public string? Copyright { get; set; }

    [JsonPropertyName("lyrics")]
    public string? Lyrics { get; set; }

    [JsonPropertyName("lrc_lyrics")]
    public string? LrcLyrics { get; set; }

    [JsonPropertyName("transcript")]
    public string? Transcript { get; set; }

    [JsonPropertyName("transcript_cues")]
    public List<MediaItemTranscriptCue>? TranscriptCues { get; set; }

    [JsonPropertyName("has_transcript")]
    public bool? HasTranscript { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("links")]
    public List<Link>? Links { get; set; }

    [JsonPropertyName("performers")]
    public List<string>? Performers { get; set; }

    [JsonPropertyName("preview")]
    public string? Preview { get; set; }

    [JsonPropertyName("popularity")]
    public long? Popularity { get; set; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; set; }

    [JsonPropertyName("languages")]
    public List<string>? Languages { get; set; }

    [JsonPropertyName("chapters")]
    public List<MediaItemChapter>? Chapters { get; set; }

    [JsonPropertyName("collections")]
    public List<MediaItemCollection>? Collections { get; set; }

    [JsonPropertyName("last_refresh")]
    public long? LastRefresh { get; set; }

    [JsonPropertyName("last_musicbrainz_lookup")]
    public long? LastMusicbrainzLookup { get; set; }

    [JsonPropertyName("total_items")]
    public long? TotalItems { get; set; }

    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

    [JsonPropertyName("fully_played")]
    public bool? FullyPlayed { get; set; }

    [JsonPropertyName("in_progress")]
    public bool? InProgress { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
