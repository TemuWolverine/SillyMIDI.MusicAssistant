#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ParametricEQBand
{
    [JsonPropertyName("frequency")]
    public double? Frequency { get; set; }

    [JsonPropertyName("q")]
    public double? Q { get; set; }

    [JsonPropertyName("gain")]
    public double? Gain { get; set; }

    [JsonPropertyName("type")]
    public ParametricEQBandType? Type { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    [JsonPropertyName("channel")]
    public AudioChannel? Channel { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
