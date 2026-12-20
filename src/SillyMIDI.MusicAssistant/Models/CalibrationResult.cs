#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class CalibrationResult
{
    [JsonPropertyName("applied")]
    public Dictionary<string, long>? Applied { get; set; }

    [JsonPropertyName("previous")]
    public Dictionary<string, long>? Previous { get; set; }

    [JsonPropertyName("manual")]
    public Dictionary<string, long>? Manual { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
