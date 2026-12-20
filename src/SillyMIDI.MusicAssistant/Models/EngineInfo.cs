#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class EngineInfo
{
    [JsonPropertyName("uid")]
    public Dictionary<string, JsonElement>? Uid { get; set; }

    [JsonPropertyName("name")]
    public Dictionary<string, JsonElement>? Name { get; set; }

    [JsonPropertyName("kind")]
    public Dictionary<string, JsonElement>? Kind { get; set; }

    [JsonPropertyName("provider")]
    public Dictionary<string, JsonElement>? Provider { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
