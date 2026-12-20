using System.Text.Json;
using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class MediaCollection : MediaItemBase
{
    [JsonPropertyName("items")]
    public List<JsonElement>? Items { get; set; }
}

