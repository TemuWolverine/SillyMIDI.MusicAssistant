#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class CalibrationSessionState
{
    [JsonPropertyName("anchor_player_id")]
    public string? AnchorPlayerId { get; set; }

    [JsonPropertyName("player_ids")]
    public List<string>? PlayerIds { get; set; }

    [JsonPropertyName("soloed_player_id")]
    public string? SoloedPlayerId { get; set; }

    [JsonPropertyName("streaming")]
    public bool? Streaming { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
