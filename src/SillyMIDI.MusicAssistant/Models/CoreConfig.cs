#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class CoreConfig
{
    [JsonPropertyName("values")]
    public Dictionary<string, ConfigEntry>? Values { get; set; }

    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("last_error")]
    public string? LastError { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
