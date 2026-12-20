using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public partial class Genre : MediaItemBase
{
    [JsonPropertyName("content_type")]
    public MediaType? ContentType { get; set; }

    [JsonPropertyName("genre_aliases")]
    public List<string>? GenreAliases { get; set; }
}
