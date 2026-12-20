#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class SortOptionInfo
{
    [JsonPropertyName("field")]
    public SortField? Field { get; set; }

    [JsonPropertyName("supports_direction")]
    public bool? SupportsDirection { get; set; }

    [JsonPropertyName("default_direction")]
    public SortDirection? DefaultDirection { get; set; }

    [JsonPropertyName("label_key")]
    public string? LabelKey { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
