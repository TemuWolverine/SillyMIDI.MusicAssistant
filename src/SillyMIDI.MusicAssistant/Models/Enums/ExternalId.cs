#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ExternalId>))]
public enum ExternalId
{
    Unknown,
    MusicbrainzArtistid,
    MusicbrainzAlbumid,
    MusicbrainzReleasegroupid,
    MusicbrainzTrackid,
    MusicbrainzRecordingid,
    Isrc,
    Barcode,
    Acoustid,
    Asin,
    Discogs,
    Tadb,
}
