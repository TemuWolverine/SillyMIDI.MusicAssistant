#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class StorageInfo
{
    [JsonPropertyName("locations")]
    public List<StorageLocation>? Locations { get; set; }

    [JsonPropertyName("can_mount_shares")]
    public bool? CanMountShares { get; set; }

    [JsonPropertyName("mount_backend")]
    public MountBackend? MountBackend { get; set; }

    [JsonPropertyName("supported_share_types")]
    public List<ShareType>? SupportedShareTypes { get; set; }

    [JsonPropertyName("supported_share_versions")]
    public Dictionary<string, List<string>>? SupportedShareVersions { get; set; }

    [JsonPropertyName("can_add_local_folder")]
    public bool? CanAddLocalFolder { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
