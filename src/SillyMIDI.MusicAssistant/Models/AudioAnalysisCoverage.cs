#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioAnalysisCoverage
{
    [JsonPropertyName("analyzed")]
    public long? Analyzed { get; set; }

    [JsonPropertyName("pending")]
    public long? Pending { get; set; }

    [JsonPropertyName("stale_version")]
    public long? StaleVersion { get; set; }

    [JsonPropertyName("analysis_version")]
    public long? AnalysisVersion { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
