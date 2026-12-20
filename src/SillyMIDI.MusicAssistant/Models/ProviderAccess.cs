#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ProviderAccess
{
    [JsonPropertyName("owner")]
    public string? Owner { get; set; }

    [JsonPropertyName("sharing")]
    public ProviderSharing? Sharing { get; set; }

    [JsonPropertyName("shared_users")]
    public List<string>? SharedUsers { get; set; }

    [JsonPropertyName("shared_playback")]
    public SharedPlayback? SharedPlayback { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
