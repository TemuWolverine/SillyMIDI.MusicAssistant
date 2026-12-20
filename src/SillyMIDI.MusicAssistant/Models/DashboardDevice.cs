#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class DashboardDevice
{
    [JsonPropertyName("dashboard_id")]
    public string? DashboardId { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("supported_types")]
    public List<DashboardType>? SupportedTypes { get; set; }

    [JsonPropertyName("provider_domain_hint")]
    public string? ProviderDomainHint { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
