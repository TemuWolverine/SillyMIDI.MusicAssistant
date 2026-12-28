using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class Audiobook : MediaItemBase
{
    [JsonPropertyName("publisher")]
    public string? Publisher { get; set; }

    [JsonPropertyName("authors")]
    public List<string>? Authors { get; set; }

    [JsonPropertyName("narrators")]
    public List<string>? Narrators { get; set; }

    [JsonPropertyName("duration")]
    public double Duration { get; set; }

    [JsonPropertyName("fully_played")]
    public bool? FullyPlayed { get; set; }

    [JsonPropertyName("resume_position_ms")]
    public double? ResumePositionMs { get; set; }

    [JsonPropertyName("resume_position_timestamp")]
    public DateTimeOffset? ResumePositionTimestamp { get; set; }
}

