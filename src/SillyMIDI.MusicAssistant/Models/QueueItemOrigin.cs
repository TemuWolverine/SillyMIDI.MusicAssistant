#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class QueueItemOrigin
{
    [JsonPropertyName("container")]
    public ItemMapping? Container { get; set; }

    [JsonPropertyName("provider_instance")]
    public string? ProviderInstance { get; set; }

    [JsonPropertyName("item_id")]
    public string? ItemId { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
