#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ActiveSourceAudioDetails
{
    [JsonPropertyName("input_format")]
    public AudioFormat? InputFormat { get; set; }

    [JsonPropertyName("input_fidelity")]
    public AudioFidelity? InputFidelity { get; set; }

    [JsonPropertyName("crossfade_mode")]
    public CrossfadeMode? CrossfadeMode { get; set; }

    [JsonPropertyName("volume_normalization_mode")]
    public VolumeNormalizationMode? VolumeNormalizationMode { get; set; }

    [JsonPropertyName("outputs")]
    public List<AudioOutputDetails>? Outputs { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
