using System.Text.Json;
using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class Item : MediaItemBase
{
    [JsonPropertyName("album")] public Album? Album { get; set; }
    [JsonPropertyName("album_type")] public string? AlbumType { get; set; }
    [JsonPropertyName("artists")] public List<Artist>? Artists { get; set; }
    [JsonPropertyName("available")] public bool? Available { get; set; }
    [JsonPropertyName("disc_number")] public int? DiscNumber { get; set; }
    [JsonPropertyName("duration")] public double? Duration { get; set; }
    [JsonPropertyName("is_editable")] public bool? IsEditable { get; set; }
    [JsonPropertyName("last_played")] public double? LastPlayed { get; set; }
    [JsonPropertyName("owner")] public string? Owner { get; set; }
    [JsonPropertyName("position")] public new JsonElement? Position { get; set; }
    [JsonPropertyName("track_number")] public int? TrackNumber { get; set; }
}
