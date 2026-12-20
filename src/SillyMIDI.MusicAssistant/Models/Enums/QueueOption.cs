#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<QueueOption>))]
public enum QueueOption
{
    Unknown,
    Play,
    Replace,
    Next,
    ReplaceNext,
    Add,
}
