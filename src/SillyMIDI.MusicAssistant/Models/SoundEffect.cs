using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class SoundEffect : MediaItemBase
{
    [JsonPropertyName("duration")]
    public double Duration { get; set; }
}

