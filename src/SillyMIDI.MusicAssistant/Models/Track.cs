using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class Track : MediaItemBase
{
    [JsonPropertyName("duration")]
    public double Duration { get; set; }

    [JsonPropertyName("artists")]
    public List<Artist>? Artists { get; set; }

    [JsonPropertyName("last_played")]
    public double? LastPlayed { get; set; }

    [JsonPropertyName("album")]
    public Album? Album { get; set; }

    [JsonPropertyName("disc_number")]
    public int DiscNumber { get; set; }

    [JsonPropertyName("track_number")]
    public int TrackNumber { get; set; }

    [JsonPropertyName("audio_metadata")]
    public AudioMetadata? AudioMetadata { get; set; }

    [JsonPropertyName("disc_subtitle")]
    public string? DiscSubtitle { get; set; }
}

