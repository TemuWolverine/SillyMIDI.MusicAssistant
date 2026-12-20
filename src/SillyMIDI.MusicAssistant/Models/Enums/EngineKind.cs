#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<EngineKind>))]
public enum EngineKind
{
    Unknown,
    Text,
    Speech,
    Image,
}
