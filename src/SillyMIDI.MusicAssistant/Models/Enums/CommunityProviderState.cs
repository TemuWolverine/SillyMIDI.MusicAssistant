#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<CommunityProviderState>))]
public enum CommunityProviderState
{
    Unknown,
    Available,
    Installed,
    UpdateAvailable,
    RestartRequired,
    Blocked,
    Unavailable,
    Withdrawn,
}
