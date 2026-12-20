#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ProviderStage>))]
public enum ProviderStage
{
    Unknown,
    Alpha,
    Beta,
    Stable,
    Experimental,
    Unmaintained,
    Deprecated,
}
