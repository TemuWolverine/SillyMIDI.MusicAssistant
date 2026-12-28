using System.Text.Json;
using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class PodcastEpisode : MediaItemBase
{
    [JsonPropertyName("podcast")]
    public JsonElement? Podcast { get; set; }

    [JsonPropertyName("duration")]
    public double Duration { get; set; }

    [JsonPropertyName("fully_played")]
    public bool? FullyPlayed { get; set; }

    [JsonPropertyName("resume_position_ms")]
    public double? ResumePositionMs { get; set; }

    [JsonPropertyName("episode_number")]
    public int? EpisodeNumber { get; set; }

    [JsonPropertyName("season")]
    public int? Season { get; set; }

    [JsonPropertyName("resume_position_timestamp")]
    public DateTimeOffset? ResumePositionTimestamp { get; set; }
}

