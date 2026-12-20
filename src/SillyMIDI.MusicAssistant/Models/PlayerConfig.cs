#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class PlayerConfig
{
    [JsonPropertyName("values")]
    public Dictionary<string, ConfigEntry>? Values { get; set; }

    [JsonPropertyName("provider")]
    public string? Provider { get; set; }

    [JsonPropertyName("player_id")]
    public string? PlayerId { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("default_name")]
    public string? DefaultName { get; set; }

    [JsonPropertyName("player_type")]
    public PlayerType? PlayerType { get; set; }

    [JsonPropertyName("setup_data")]
    public Dictionary<string, JsonElement>? SetupData { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
