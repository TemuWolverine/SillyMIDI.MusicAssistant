#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioMetadata
{
    [JsonPropertyName("bpm")]
    public double? Bpm { get; set; }

    [JsonPropertyName("musical_key")]
    public string? MusicalKey { get; set; }

    [JsonPropertyName("camelot_key")]
    public string? CamelotKey { get; set; }

    [JsonPropertyName("energy_level")]
    public long? EnergyLevel { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
