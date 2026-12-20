using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

[NotifyPropertyChanged]
public partial class Player : IResult
{
    [JsonPropertyName("active_group")] public string? ActiveGroup { get; set; }
    [JsonPropertyName("active_output_protocol")] public string? ActiveOutputProtocol { get; set; }
    [JsonPropertyName("active_sound_mode")] public string? ActiveSoundMode { get; set; }
    [JsonPropertyName("active_source")] public string? ActiveSource { get; set; }
    [JsonPropertyName("active_source_audio")] public ActiveSourceAudioDetails? ActiveSourceAudio { get; set; }
    [JsonPropertyName("available")] public bool Available { get; set; }
    [JsonPropertyName("can_group_with")] public List<string>? CanGroupWith { get; set; }
    [JsonPropertyName("channel_layout")] public ChannelLayout? ChannelLayout { get; set; }

    [JsonPropertyName("current_media")]
    [NotifyingProperty] public partial CurrentMedia? CurrentMedia { get; set; }

    [JsonPropertyName("device_info")] public DeviceInfo? DeviceInfo { get; set; }
    [JsonPropertyName("display_name")] public string? DisplayName { get; set; }
    [NotifyingProperty][JsonPropertyName("elapsed_time")] public partial double? ElapsedTime { get; set; }
    [JsonPropertyName("elapsed_time_last_updated")] public double? ElapsedTimeLastUpdated { get; set; }
    [JsonPropertyName("enabled")] public bool Enabled { get; set; }
    [JsonPropertyName("expose_to_ha")] public bool ExposedToHA { get; set; }
    [JsonPropertyName("extra_attributes")] public Dictionary<string, JsonElement>? ExtraAttributes { get; set; }
    [JsonPropertyName("extra_data")] public ExtraData? ExtraData { get; set; }
    [JsonPropertyName("group_members")] public List<string>? GroupMembers { get; set; }
    [JsonPropertyName("group_volume")] public int? GroupVolume { get; set; }
    [JsonPropertyName("group_volume_muted")] public bool? GroupVolumeMuted { get; set; }
    [JsonPropertyName("has_setup_flow")] public bool HasSetupFlow { get; set; }
    [JsonPropertyName("hide_in_ui")] public bool HideInUi { get; set; }
    [JsonPropertyName("icon")] public string? Icon { get; set; }
    [JsonPropertyName("last_seen")] public double? LastSeen { get; set; }
    [JsonPropertyName("legacy_ids")] public List<string>? LegacyIds { get; set; }
    [JsonPropertyName("mute_control")] public string? MuteControl { get; set; }
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("needs_setup")] public bool NeedsSetup { get; set; }
    [JsonPropertyName("options")] public List<PlayerOption>? Options { get; set; }
    [JsonPropertyName("output_protocols")] public List<OutputProtocol>? OutputProtocols { get; set; }

    [JsonPropertyName("playback_state")]
    [NotifyingProperty]
    public partial PlaybackState PlaybackState { get; set; }

    [JsonPropertyName("player_id")] public string? PlayerId { get; set; }
    [JsonPropertyName("power_control")] public string? PowerControl { get; set; }
    [NotifyingProperty][JsonPropertyName("powered")] public partial bool Powered { get; set; }
    [JsonPropertyName("private")] public bool Private { get; set; }
    [JsonPropertyName("protocols")] public List<PlayerProtocolInfo>? Protocols { get; set; }
    [JsonPropertyName("provider")] public string? Provider { get; set; }
    [JsonPropertyName("setup_reason")] public string? SetupReason { get; set; }
    [JsonPropertyName("sleep_timer_expires_at")] public double? SleepTimerExpiresAt { get; set; }
    [JsonPropertyName("sleep_timer_mode")] public SleepTimerMode? SleepTimerMode { get; set; }
    [JsonPropertyName("sound_mode_list")] public List<PlayerSoundMode>? SoundModeList { get; set; }
    [JsonPropertyName("source_list")] public List<SourceList>? SourceList { get; set; }
    [JsonPropertyName("state")] public string? State { get; set; }
    [JsonPropertyName("static_group_members")] public List<string>? StaticGroupMembers { get; set; }
    [JsonPropertyName("supported_features")] public List<PlayerFeature>? SupportedFeatures { get; set; }
    [JsonPropertyName("synced_to")] public string? SyncedTo { get; set; }
    [JsonPropertyName("type")] public PlayerType Type { get; set; }
    [JsonPropertyName("unavailable_since")] public double? UnavailableSince { get; set; }
    [JsonPropertyName("volume_control")] public string? VolumeControl { get; set; }

    [JsonPropertyName("volume_level")]
    [NotifyingProperty]
    public partial int? VolumeLevel { get; set; }

    [JsonPropertyName("volume_muted")][NotifyingProperty] public partial bool? VolumeMuted { get; set; }
}
