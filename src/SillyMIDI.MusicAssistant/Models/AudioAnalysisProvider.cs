#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class AudioAnalysisProvider
{
    [JsonPropertyName("analysis_version")]
    public long? AnalysisVersion { get; set; }

    [JsonPropertyName("media_types")]
    public Dictionary<string, JsonElement>? MediaTypes { get; set; }

    [JsonPropertyName("max_analysis_duration")]
    public Dictionary<string, JsonElement>? MaxAnalysisDuration { get; set; }

    [JsonPropertyName("has_unloadable_models")]
    public bool? HasUnloadableModels { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
