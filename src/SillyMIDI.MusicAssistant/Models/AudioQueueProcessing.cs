#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioQueueProcessing
{
    [JsonPropertyName("pcm_format")]
    public AudioFormat? PcmFormat { get; set; }

    [JsonPropertyName("normalization")]
    public AudioNormalizationDetails? Normalization { get; set; }

    [JsonPropertyName("playback_speed")]
    public double? PlaybackSpeed { get; set; }

    [JsonPropertyName("crossfade_mode")]
    public CrossfadeMode? CrossfadeMode { get; set; }

    [JsonPropertyName("overlay_active")]
    public bool? OverlayActive { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
