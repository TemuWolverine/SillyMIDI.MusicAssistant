#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class ConfigEntry
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("type")]
    public ConfigEntryType? Type { get; set; }

    [JsonPropertyName("default_value")]
    public JsonElement? DefaultValue { get; set; }

    [JsonPropertyName("required")]
    public bool? Required { get; set; }

    [JsonPropertyName("options")]
    public List<ConfigValueOption>? Options { get; set; }

    [JsonPropertyName("range")]
    public List<long>? Range { get; set; }

    [JsonPropertyName("step")]
    public double? Step { get; set; }

    [JsonPropertyName("format")]
    public string? Format { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("help_link")]
    public string? HelpLink { get; set; }

    [JsonPropertyName("multi_value")]
    public bool? MultiValue { get; set; }

    [JsonPropertyName("expanded_options")]
    public bool? ExpandedOptions { get; set; }

    [JsonPropertyName("depends_on")]
    public string? DependsOn { get; set; }

    [JsonPropertyName("depends_on_value")]
    public JsonElement? DependsOnValue { get; set; }

    [JsonPropertyName("depends_on_value_not")]
    public JsonElement? DependsOnValueNot { get; set; }

    [JsonPropertyName("hidden")]
    public bool? Hidden { get; set; }

    [JsonPropertyName("read_only")]
    public bool? ReadOnly { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("action")]
    public string? Action { get; set; }

    [JsonPropertyName("action_label")]
    public string? ActionLabel { get; set; }

    [JsonPropertyName("immediate_apply")]
    public bool? ImmediateApply { get; set; }

    [JsonPropertyName("requires_reload")]
    public bool? RequiresReload { get; set; }

    [JsonPropertyName("advanced")]
    public bool? Advanced { get; set; }

    [JsonPropertyName("destructive")]
    public bool? Destructive { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("category_label")]
    public string? CategoryLabel { get; set; }

    [JsonPropertyName("value")]
    public JsonElement? Value { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
