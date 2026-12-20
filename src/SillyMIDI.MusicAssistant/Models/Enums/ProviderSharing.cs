#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ProviderSharing>))]
public enum ProviderSharing
{
    Unknown,
    Private,
    Selected,
    Members,
    Everyone,
}
