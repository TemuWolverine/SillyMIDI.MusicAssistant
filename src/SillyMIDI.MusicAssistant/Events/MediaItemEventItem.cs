using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models;

namespace SillyMIDI.MusicAssistant.Events;

public class MediaItemEventItem : MediaItem
{
    
    [JsonPropertyName("seconds_played")]
    public double? SecondsPlayed { get; set; }
    
    [JsonPropertyName("fully_played")]
    public bool? FullyPlayed { get; set; }
    
    [JsonPropertyName("is_playing")]
    public bool? IsPlaying { get; set; }
    
    [JsonPropertyName("mbid")]
    public string? Mbid { get; set; }
    
    [JsonPropertyName("artist")]
    public string? Artist { get; set; }

    //[JsonPropertyName("artists")] 
    //public new List<string>? Artists { get; set; }

    [JsonPropertyName("artist_mbids")]
    public List<string>? ArtistMbids { get; set; }
    
    [JsonPropertyName("album_mbid")]
    public string? AlbumMbid { get; set; }
    
    [JsonPropertyName("album_artist")]
    public string? AlbumArtist { get; set; }
    
    [JsonPropertyName("album_artist_mbids")]
    public List<string>? AlbumArtistMbids { get; set; }
    
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }
    
    [JsonPropertyName("userid")]
    public string? Userid { get; set; }
}