#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<SortField>))]
public enum SortField
{
    Unknown,
    Name,
    SortName,
    TimestampAdded,
    TimestampModified,
    LastPlayed,
    PlayCount,
    Duration,
    Year,
    Position,
    ArtistName,
    Random,
    RandomPlayCount,
    TrackNumber,
    AlbumName,
    Provider,
    FavoriteTimestamp,
    Original,
    ReleaseDate,
}
