using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

/// <summary>
/// Server information returned by the <c>info</c> command or initial WebSocket greeting.
/// </summary>
public sealed class ServerInfo
{
    [JsonPropertyName("server_id")]
    public string? ServerId { get; set; }

    [JsonPropertyName("server_version")]
    public string? ServerVersion { get; set; }

    [JsonPropertyName("schema_version")]
    public int SchemaVersion { get; set; }

    [JsonPropertyName("min_supported_schema_version")]
    public int MinSupportedSchemaVersion { get; set; }

    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; set; }

    [JsonPropertyName("homeassistant_addon")]
    public bool HomeAssistantAddon { get; set; }

    [JsonPropertyName("onboard_done")]
    public bool OnboardDone { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("status")]
    public CoreState Status { get; set; }

    [JsonPropertyName("internal_url")]
    public string? InternalUrl { get; set; }

    [JsonPropertyName("external_url")]
    public string? ExternalUrl { get; set; }

    [JsonPropertyName("has_remote_access")]
    public bool HasRemoteAccess { get; set; }

    [JsonPropertyName("unsupported_install")]
    public bool UnsupportedInstall { get; set; }

    [JsonPropertyName("dev_mode")]
    public bool DevMode { get; set; }

    [JsonPropertyName("unsupported_cpu")]
    public bool UnsupportedCpu { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
