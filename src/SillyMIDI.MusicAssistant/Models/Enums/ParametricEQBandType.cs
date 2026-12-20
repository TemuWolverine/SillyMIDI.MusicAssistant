#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ParametricEQBandType>))]
public enum ParametricEQBandType
{
    Unknown,
    Peak,
    HighShelf,
    LowShelf,
    HighPass,
    LowPass,
    Notch,
}
