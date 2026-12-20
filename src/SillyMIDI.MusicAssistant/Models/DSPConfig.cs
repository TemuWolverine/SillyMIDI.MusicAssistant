#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class DSPConfig
{
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    [JsonPropertyName("filters")]
    public List<JsonElement>? Filters { get; set; }

    [JsonPropertyName("input_gain")]
    public double? InputGain { get; set; }

    [JsonPropertyName("output_gain")]
    public double? OutputGain { get; set; }

    [JsonPropertyName("preset_id")]
    public string? PresetId { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
