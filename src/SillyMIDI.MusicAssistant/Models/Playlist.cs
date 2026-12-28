using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public class Playlist : MediaItemBase
{
    [JsonPropertyName("owner")]
    public string? Owner { get; set; }

    [JsonPropertyName("is_editable")]
    public bool? IsEditable { get; set; }

    [JsonPropertyName("is_dynamic")]
    public bool? IsDynamic { get; set; }

    [JsonPropertyName("supported_mediatypes")]
    public List<MediaType>? SupportedMediaTypes { get; set; }

    [JsonPropertyName("access")]
    public PlaylistAccess? Access { get; set; }

    [JsonPropertyName("translation_params")]
    public List<string>? TranslationParams { get; set; }
}
