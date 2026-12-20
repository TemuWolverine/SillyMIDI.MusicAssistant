#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ListeningTimeItem
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("minutes")]
    public double? Minutes { get; set; }

    [JsonPropertyName("item")]
    public ItemMapping? Item { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
