using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class Radio : MediaItemBase
{
    [JsonPropertyName("translation_params")]
    public List<string>? TranslationParams { get; set; }

    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

    [JsonPropertyName("is_dynamic")]
    public bool IsDynamic { get; set; }

    [JsonPropertyName("is_endless")]
    public bool IsEndless { get; set; } = true;
}

