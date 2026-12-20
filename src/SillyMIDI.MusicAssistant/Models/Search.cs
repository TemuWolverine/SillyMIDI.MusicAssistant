using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

/// <summary>
/// Search results returned by <c>music/search</c>.
/// </summary>
public class Search
{
    [JsonPropertyName("albums")]
    public List<Album>? Albums { get; set; }

    [JsonPropertyName("artists")]
    public List<Artist>? Artists { get; set; }

    [JsonPropertyName("audiobooks")]
    public List<Audiobook>? Audiobooks { get; set; }

    [JsonPropertyName("genres")]
    public List<Genre>? Genres { get; set; }

    [JsonPropertyName("playlists")]
    public List<Playlist>? Playlists { get; set; }

    [JsonPropertyName("podcasts")]
    public List<Podcast>? Podcasts { get; set; }

    [JsonPropertyName("radio")]
    public List<Radio>? Radio { get; set; }

    [JsonPropertyName("sound_effects")]
    public List<SoundEffect>? SoundEffects { get; set; }

    [JsonPropertyName("tracks")]
    public List<Item>? Tracks { get; set; }
}
