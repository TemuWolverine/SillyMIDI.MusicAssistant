#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class HassControlEntitySearchResult
{
    [JsonPropertyName("groups")]
    public Dictionary<string, JsonElement>? Groups { get; set; }

    [JsonPropertyName("truncated")]
    public Dictionary<string, JsonElement>? Truncated { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
