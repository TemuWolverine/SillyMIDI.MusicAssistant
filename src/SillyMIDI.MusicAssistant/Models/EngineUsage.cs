#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class EngineUsage
{
    [JsonPropertyName("owner_type")]
    public Dictionary<string, JsonElement>? OwnerType { get; set; }

    [JsonPropertyName("owner")]
    public Dictionary<string, JsonElement>? Owner { get; set; }

    [JsonPropertyName("domain")]
    public Dictionary<string, JsonElement>? Domain { get; set; }

    [JsonPropertyName("name")]
    public Dictionary<string, JsonElement>? Name { get; set; }

    [JsonPropertyName("key")]
    public Dictionary<string, JsonElement>? Key { get; set; }

    [JsonPropertyName("kind")]
    public Dictionary<string, JsonElement>? Kind { get; set; }

    [JsonPropertyName("in_setup_data")]
    public Dictionary<string, JsonElement>? InSetupData { get; set; }

    [JsonPropertyName("follows_default")]
    public Dictionary<string, JsonElement>? FollowsDefault { get; set; }

    [JsonPropertyName("engine")]
    public Dictionary<string, JsonElement>? Engine { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
