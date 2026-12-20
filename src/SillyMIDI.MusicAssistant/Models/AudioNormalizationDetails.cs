#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioNormalizationDetails
{
    [JsonPropertyName("mode")]
    public VolumeNormalizationMode? Mode { get; set; }

    [JsonPropertyName("measurement_source")]
    public AudioNormalizationMeasurementSource? MeasurementSource { get; set; }

    [JsonPropertyName("target_lufs")]
    public double? TargetLufs { get; set; }

    [JsonPropertyName("measured_lufs")]
    public double? MeasuredLufs { get; set; }

    [JsonPropertyName("applied_gain_db")]
    public double? AppliedGainDb { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
