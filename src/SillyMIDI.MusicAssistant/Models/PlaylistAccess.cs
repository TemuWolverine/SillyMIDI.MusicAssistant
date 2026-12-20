#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class PlaylistAccess
{
    [JsonPropertyName("owner")]
    public string? Owner { get; set; }

    [JsonPropertyName("sharing")]
    public ProviderSharing? Sharing { get; set; }

    [JsonPropertyName("shared_users")]
    public List<string>? SharedUsers { get; set; }

    [JsonPropertyName("collaborative")]
    public bool? Collaborative { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
