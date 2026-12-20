#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<PlayerType>))]
public enum PlayerType
{
    Unknown,
    Player,
    MultiChannel,
    StereoPair,
    Group,
    Protocol,
    Display,
    Visualizer,
    Light,
    Source,
    Controller,
}
