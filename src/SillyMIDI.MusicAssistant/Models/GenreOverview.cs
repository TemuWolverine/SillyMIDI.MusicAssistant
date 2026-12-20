using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public partial class GenreOverview : MediaItemBase
{
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    [JsonPropertyName("icon")]
    public JsonElement? Icon { get; set; }

    [JsonPropertyName("items")]
    public List<Item>? Items { get; set; }

    [JsonPropertyName("subtitle")]
    public JsonElement? Subtitle { get; set; }
}
