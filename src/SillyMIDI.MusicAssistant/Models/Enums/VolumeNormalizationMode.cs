#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<VolumeNormalizationMode>))]
public enum VolumeNormalizationMode
{
    Unknown,
    Disabled,
    Dynamic,
    MeasurementOnly,
    FallbackFixedGain,
    FixedGain,
    FallbackDynamic,
    Source,
}
