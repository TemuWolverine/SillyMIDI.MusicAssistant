#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<LinkType>))]
public enum LinkType
{
    Unknown,
    Website,
    Facebook,
    Twitter,
    Lastfm,
    Youtube,
    Instagram,
    Snapchat,
    Tiktok,
    Discogs,
    Wikipedia,
    Allmusic,
}
