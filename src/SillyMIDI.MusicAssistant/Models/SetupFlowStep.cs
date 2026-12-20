#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class SetupFlowStep
{
    [JsonPropertyName("flow_id")]
    public string? FlowId { get; set; }

    [JsonPropertyName("step_id")]
    public string? StepId { get; set; }

    [JsonPropertyName("type")]
    public FlowStepType? Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("entries")]
    public List<ConfigEntry>? Entries { get; set; }

    [JsonPropertyName("errors")]
    public Dictionary<string, string>? Errors { get; set; }

    [JsonPropertyName("last_step")]
    public bool? LastStep { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("copy_text")]
    public string? CopyText { get; set; }

    [JsonPropertyName("progress_text")]
    public string? ProgressText { get; set; }

    [JsonPropertyName("progress")]
    public double? Progress { get; set; }

    [JsonPropertyName("image")]
    public string? Image { get; set; }

    [JsonPropertyName("expires_at")]
    public double? ExpiresAt { get; set; }

    [JsonPropertyName("result")]
    public Dictionary<string, string>? Result { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
