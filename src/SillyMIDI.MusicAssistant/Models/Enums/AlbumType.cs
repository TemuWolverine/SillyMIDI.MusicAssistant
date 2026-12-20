#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<AlbumType>))]
public enum AlbumType
{
    Unknown,
    Album,
    Single,
    Live,
    Soundtrack,
    Compilation,
    Ep,
}
