#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant.Models;

public partial class CommunityProvider
{
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("repository")]
    public string? Repository { get; set; }

    [JsonPropertyName("maintainers")]
    public List<string>? Maintainers { get; set; }

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    [JsonPropertyName("manifest")]
    public ProviderManifest? Manifest { get; set; }

    [JsonPropertyName("state")]
    public CommunityProviderState? State { get; set; }

    [JsonPropertyName("installed_version")]
    public string? InstalledVersion { get; set; }

    [JsonPropertyName("latest_version")]
    public string? LatestVersion { get; set; }

    [JsonPropertyName("update_version")]
    public string? UpdateVersion { get; set; }

    [JsonPropertyName("pending_version")]
    public string? PendingVersion { get; set; }

    [JsonPropertyName("failed_version")]
    public string? FailedVersion { get; set; }

    [JsonPropertyName("added")]
    public string? Added { get; set; }

    [JsonPropertyName("released")]
    public string? Released { get; set; }

    [JsonPropertyName("release_url")]
    public string? ReleaseUrl { get; set; }

    [JsonPropertyName("release_notes")]
    public string? ReleaseNotes { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("reason_url")]
    public string? ReasonUrl { get; set; }

    [JsonPropertyName("error")]
    public ProviderError? Error { get; set; }

    [JsonPropertyName("notice")]
    public string? Notice { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
