using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public partial class QueuedItem
{
    [JsonPropertyName("available")]
    public bool Available { get; set; } = true;

    [JsonPropertyName("added_by_autoplay")]
    public bool AddedByAutoplay { get; set; }

    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

    [JsonPropertyName("extra_attributes")]
    public Dictionary<string, JsonElement>? ExtraAttributes { get; set; }

    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("index")]
    public int? Index { get; set; }

    [NotifyingProperty]
    [JsonPropertyName("media_item")]
    public partial MediaItem? MediaItem { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("origin")]
    public QueueItemOrigin? Origin { get; set; }

    [JsonPropertyName("queue_id")]
    public string? QueueId { get; set; }

    [JsonPropertyName("queue_item_id")]
    public string? QueueItemId { get; set; }

    [NotifyingProperty]
    [JsonPropertyName("sort_index")]
    public partial int SortIndex { get; set; }

    [JsonPropertyName("streamdetails")]
    public Streamdetails? StreamDetails { get; set; }

    [JsonPropertyName("userid")]
    public string? UserId { get; set; }
}
