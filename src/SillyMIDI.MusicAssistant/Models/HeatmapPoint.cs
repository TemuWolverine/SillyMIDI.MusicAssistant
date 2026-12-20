#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class HeatmapPoint
{
    [JsonPropertyName("hour")]
    public long? Hour { get; set; }

    [JsonPropertyName("weekday")]
    public long? Weekday { get; set; }

    [JsonPropertyName("value")]
    public long? Value { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
