#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class PlayerQueueConfig
{
    [JsonPropertyName("values")]
    public Dictionary<string, ConfigEntry>? Values { get; set; }

    [JsonPropertyName("queue_id")]
    public string? QueueId { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
