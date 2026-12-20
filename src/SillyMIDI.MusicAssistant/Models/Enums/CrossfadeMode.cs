#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<CrossfadeMode>))]
public enum CrossfadeMode
{
    Unknown,
    SmartCrossfade,
    StandardCrossfade,
    VoiceOver,
    Disabled,
    Source,
}
