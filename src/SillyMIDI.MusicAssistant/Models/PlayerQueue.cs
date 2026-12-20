using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public partial class PlayerQueue
{
    [JsonPropertyName("queue_id")]
    public string? QueueId { get; set; }

    [JsonPropertyName("active")]
    [NotifyingProperty]
    public partial bool Active { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("available")]
    [NotifyingProperty]
    public partial bool Available { get; set; }

    [JsonPropertyName("items")]
    public long Items { get; set; }

    [JsonPropertyName("shuffle_enabled")]
    [NotifyingProperty]
    public partial bool ShuffleEnabled { get; set; }

    [JsonPropertyName("repeat_mode")]
    [NotifyingProperty]
    public partial RepeatMode? RepeatMode { get; set; }

    [JsonPropertyName("crossfade_enabled")]
    public bool CrossfadeEnabled { get; set; }

    [JsonPropertyName("crossfade_available")]
    public bool CrossfadeAvailable { get; set; }

    [JsonPropertyName("autoplay_enabled")]
    public bool AutoplayEnabled { get; set; }

    [JsonPropertyName("overlay_enabled")]
    public bool OverlayEnabled { get; set; }

    [JsonPropertyName("overlay_source")]
    public ItemMapping? OverlaySource { get; set; }

    [JsonPropertyName("overlay_volume")]
    public int? OverlayVolume { get; set; }

    [JsonPropertyName("smart_fades_active")]
    public bool SmartFadesActive { get; set; }

    [JsonPropertyName("smart_shuffle_active")]
    public bool SmartShuffleActive { get; set; }

    [JsonPropertyName("dont_stop_the_music_enabled")]
    [NotifyingProperty]
    public partial bool DontStopTheMusicEnabled { get; set; }

    [JsonPropertyName("current_index")]
    [NotifyingProperty]
    public partial long? CurrentIndex { get; set; }

    [JsonPropertyName("index_in_buffer")]
    public long? IndexInBuffer { get; set; }

    [JsonPropertyName("last_locked_index")]
    public long? LastLockedIndex { get; set; }

    [JsonPropertyName("ended")]
    public bool Ended { get; set; }

    [JsonPropertyName("elapsed_time")]
    public double? ElapsedTime { get; set; }

    [JsonPropertyName("elapsed_time_last_updated")]
    public double? ElapsedTimeLastUpdated { get; set; }

    [JsonPropertyName("playback_speed")]
    public double? PlaybackSpeed { get; set; }

    [JsonPropertyName("state")]
    [NotifyingProperty]
    public partial PlaybackState State { get; set; }

    [JsonPropertyName("current_item")]
    [NotifyingProperty]
    public partial QueuedItem? CurrentItem { get; set; }

    [JsonPropertyName("next_item")]
    public QueuedItem? NextItem { get; set; }

    [JsonPropertyName("sources")]
    public List<ItemMapping>? Sources { get; set; }

    [JsonPropertyName("flow_mode")]
    public bool FlowMode { get; set; }

    [JsonPropertyName("resume_pos")]
    public double? ResumePos { get; set; }

    [JsonPropertyName("is_dynamic")]
    public bool IsDynamic { get; set; }

    [JsonPropertyName("extra_attributes")]
    public Dictionary<string, JsonElement>? ExtraAttributes { get; set; }
}
