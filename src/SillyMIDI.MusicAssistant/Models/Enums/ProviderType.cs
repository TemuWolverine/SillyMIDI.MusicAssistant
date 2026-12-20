#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ProviderType>))]
public enum ProviderType
{
    Unknown,
    Music,
    Player,
    Metadata,
    Plugin,
    Core,
    AudioAnalysis,
    Auth,
}
