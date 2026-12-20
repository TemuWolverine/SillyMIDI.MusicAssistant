#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioProcessingChain
{
    [JsonPropertyName("input_fidelity")]
    public AudioFidelity? InputFidelity { get; set; }

    [JsonPropertyName("queue_processing")]
    public AudioQueueProcessing? QueueProcessing { get; set; }

    [JsonPropertyName("outputs")]
    public List<AudioOutputDetails>? Outputs { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
