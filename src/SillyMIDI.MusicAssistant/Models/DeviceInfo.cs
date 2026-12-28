using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class DeviceInfo
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }
    
    [JsonPropertyName("address")]
    public string? Address { get; set; }
    
    [JsonPropertyName("manufacturer")]
    public string? Manufacturer { get; set; }

    [JsonPropertyName("software_version")]
    public string? SoftwareVersion { get; set; }

    [JsonPropertyName("model_id")]
    public string? ModelId { get; set; }

    [JsonPropertyName("manufacturer_id")]
    public string? ManufacturerId { get; set; }

    [JsonPropertyName("identifiers")]
    public Dictionary<string, string>? Identifiers { get; set; }
}