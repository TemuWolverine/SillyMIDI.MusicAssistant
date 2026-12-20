#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class StorageLocation
{
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("usage")]
    public StorageUsage? Usage { get; set; }

    [JsonPropertyName("kind")]
    public StorageKind? Kind { get; set; }

    [JsonPropertyName("available")]
    public bool? Available { get; set; }

    [JsonPropertyName("read_only")]
    public bool? ReadOnly { get; set; }

    [JsonPropertyName("managed")]
    public bool? Managed { get; set; }

    [JsonPropertyName("backend")]
    public MountBackend? Backend { get; set; }

    [JsonPropertyName("fstype")]
    public string? Fstype { get; set; }

    [JsonPropertyName("mountpoint")]
    public string? Mountpoint { get; set; }

    [JsonPropertyName("share_name")]
    public string? ShareName { get; set; }

    [JsonPropertyName("share_type")]
    public ShareType? ShareType { get; set; }

    [JsonPropertyName("server")]
    public string? Server { get; set; }

    [JsonPropertyName("share")]
    public string? Share { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("version")]
    public string? Version { get; set; }

    [JsonPropertyName("free_space_gb")]
    public double? FreeSpaceGb { get; set; }

    [JsonPropertyName("total_space_gb")]
    public double? TotalSpaceGb { get; set; }

    [JsonPropertyName("used_space_gb")]
    public double? UsedSpaceGb { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("used_by")]
    public List<string>? UsedBy { get; set; }

    [JsonPropertyName("read_by")]
    public List<string>? ReadBy { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
