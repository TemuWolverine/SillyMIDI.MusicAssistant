using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models.Auth;

/// <summary>Request payload for REST <c>POST /auth/login</c>.</summary>
public sealed class RestLoginRequest
{
    [JsonPropertyName("provider_id")]
    public string ProviderId { get; set; } = "builtin";

    [JsonPropertyName("credentials")]
    public Dictionary<string, string> Credentials { get; set; } = new();
}

/// <summary>Request payload for REST <c>POST /setup</c>.</summary>
public sealed class RestSetupRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
}

/// <summary>Response payload for REST <c>POST /auth/login</c> and <c>POST /setup</c>.</summary>
public sealed class RestAuthResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("user")]
    public User? User { get; set; }
}
