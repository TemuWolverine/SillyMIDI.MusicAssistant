#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ConfigActionResult
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("open_url")]
    public string? OpenUrl { get; set; }

    [JsonPropertyName("translation_key")]
    public string? TranslationKey { get; set; }

    [JsonPropertyName("translation_args")]
    public List<JsonElement>? TranslationArgs { get; set; }

    [JsonPropertyName("translation_owner")]
    public string? TranslationOwner { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
