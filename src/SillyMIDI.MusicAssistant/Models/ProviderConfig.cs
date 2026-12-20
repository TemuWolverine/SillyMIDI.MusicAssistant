#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ProviderConfig
{
    [JsonPropertyName("values")]
    public Dictionary<string, ConfigEntry>? Values { get; set; }

    [JsonPropertyName("type")]
    public ProviderType? Type { get; set; }

    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("instance_id")]
    public string? InstanceId { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("default_name")]
    public string? DefaultName { get; set; }

    [JsonPropertyName("last_error")]
    public ProviderError? LastError { get; set; }

    [JsonPropertyName("access")]
    public ProviderAccess? Access { get; set; }

    [JsonPropertyName("status")]
    public ProviderStatus? Status { get; set; }

    [JsonPropertyName("setup_data")]
    public Dictionary<string, JsonElement>? SetupData { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
