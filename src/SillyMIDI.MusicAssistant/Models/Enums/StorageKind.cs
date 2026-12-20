#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<StorageKind>))]
public enum StorageKind
{
    Unknown,
    BuiltinMedia,
    ContainerVolume,
    NetworkShare,
    Removable,
    LocalDisk,
    Manual,
}
