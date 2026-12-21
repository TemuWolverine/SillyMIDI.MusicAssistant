using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models;

namespace SillyMIDI.MusicAssistant.Events;

public class PlayerConfigEventResponse : BaseEventResponse
{
    [JsonPropertyName("data")]
    public new PlayerConfig? Data { get; set; }
}
