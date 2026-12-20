#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class MediaItemPalette
{
    [JsonPropertyName("background_dark")]
    public List<long>? BackgroundDark { get; set; }

    [JsonPropertyName("background_light")]
    public List<long>? BackgroundLight { get; set; }

    [JsonPropertyName("primary")]
    public List<long>? Primary { get; set; }

    [JsonPropertyName("accent")]
    public List<long>? Accent { get; set; }

    [JsonPropertyName("on_dark")]
    public List<long>? OnDark { get; set; }

    [JsonPropertyName("on_light")]
    public List<long>? OnLight { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
