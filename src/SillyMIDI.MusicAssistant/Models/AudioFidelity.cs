#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioFidelity
{
    [JsonPropertyName("quality")]
    public AudioQuality? Quality { get; set; }

    [JsonPropertyName("bit_perfect")]
    public bool? BitPerfect { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
