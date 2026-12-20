#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ConfigEntryType>))]
public enum ConfigEntryType
{
    Unknown,
    Boolean,
    String,
    SecureString,
    Integer,
    Float,
    Label,
    SplittedString,
    Divider,
    Action,
    Icon,
    Alert,
    Image,
    Url,
    PairingCode,
    Folder,
}
