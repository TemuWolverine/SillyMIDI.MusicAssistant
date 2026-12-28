using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public abstract partial class MediaItemBase
{
    [JsonPropertyName("item_id")] public string? ItemId { get; set; }
    [JsonPropertyName("provider")] public string? Provider { get; set; }
    [NotifyingProperty][JsonPropertyName("name")] public partial string Name { get; set; }
    [JsonPropertyName("version")] public string? Version { get; set; }
    [JsonPropertyName("sort_name")] public string? SortName { get; set; }
    [JsonPropertyName("uri")] public string? Uri { get; set; }
    [JsonPropertyName("external_ids")] public List<List<string>>? ExternalIds { get; set; }
    [JsonPropertyName("is_playable")] public bool IsPlayable { get; set; }
    [JsonPropertyName("translation_key")] public string? TranslationKey { get; set; }
    [JsonPropertyName("media_type")] public MediaType MediaType { get; set; }
    [JsonPropertyName("provider_mappings")] public List<ProviderMapping>? ProviderMappings { get; set; }
    [JsonPropertyName("metadata")] public Metadata? Metadata { get; set; }
    [NotifyingProperty][JsonPropertyName("favorite")] public partial bool? Favorite { get; set; }
    [JsonPropertyName("year")] public int? Year { get; set; }
    [JsonPropertyName("image")] public Image? Image { get; set; }
    [JsonPropertyName("date_added")] public string? DateAdded { get; set; }
    [JsonPropertyName("position")] public int? Position { get; set; }
    [JsonPropertyName("extra_attributes")] public Dictionary<string, JsonElement>? ExtraAttributes { get; set; }
}
