using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public class Album : MediaItemBase
{
    [JsonPropertyName("artists")]
    public List<Artist>? Artists { get; set; }

    [JsonPropertyName("album_type")]
    public AlbumType AlbumType { get; set; }
}
