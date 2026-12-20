#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<CoreState>))]
public enum CoreState
{
    Unknown,
    Starting,
    Running,
    Stopping,
    Stopped,
}
