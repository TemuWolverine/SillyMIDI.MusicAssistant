#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioOutputDetails
{
    [JsonPropertyName("player_ids")]
    public List<string>? PlayerIds { get; set; }

    [JsonPropertyName("dsp")]
    public AudioDSPDetails? Dsp { get; set; }

    [JsonPropertyName("source_channel")]
    public AudioChannel? SourceChannel { get; set; }

    [JsonPropertyName("output_format")]
    public AudioFormat? OutputFormat { get; set; }

    [JsonPropertyName("fidelity")]
    public AudioFidelity? Fidelity { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
