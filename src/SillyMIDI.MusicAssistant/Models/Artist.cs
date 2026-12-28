using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public class Artist : MediaItemBase
{
    [JsonPropertyName("available")]
    public bool Available { get; set; }

    [JsonPropertyName("artist_type")]
    public ArtistType ArtistType { get; set; } = ArtistType.Singer;
}
