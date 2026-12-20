#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<StorageUsage>))]
public enum StorageUsage
{
    Unknown,
    Media,
    Data,
    Cache,
}
