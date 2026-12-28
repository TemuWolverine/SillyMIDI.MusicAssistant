using System.Text.Json;
using System.Text.Json.Serialization;

namespace SillyMIDI.MusicAssistant.Models;

public class Streamdetails
{
    [JsonPropertyName("provider")] public string? Provider { get; set; }
    [JsonPropertyName("item_id")] public string? ItemId { get; set; }
    [JsonPropertyName("audio_format")] public AudioFormat? AudioFormat { get; set; }
    [JsonPropertyName("media_type")] public string? MediaType { get; set; }
    [JsonPropertyName("stream_type")] public string? StreamType { get; set; }
    [JsonPropertyName("duration")] public double? Duration { get; set; }
    [JsonPropertyName("size")] public JsonElement? Size { get; set; }
    [JsonPropertyName("stream_metadata")] public JsonElement? StreamMetadata { get; set; }
    [JsonPropertyName("loudness")] public double? Loudness { get; set; }
    [JsonPropertyName("loudness_album")] public double? LoudnessAlbum { get; set; }
    [JsonPropertyName("prefer_album_loudness")] public bool PreferAlbumLoudness { get; set; }
    [JsonPropertyName("volume_normalization_mode")] public string? VolumeNormalizationMode { get; set; }
    [JsonPropertyName("volume_normalization_gain_correct")] public double? VolumeNormalizationGainCorrect { get; set; }
    [JsonPropertyName("target_loudness")] public double TargetLoudness { get; set; }

    // public Dsp dsp { get; set; }
    [JsonPropertyName("stream_title")] public JsonElement? StreamTitle { get; set; }
    [JsonPropertyName("audio_processing")] public AudioProcessingChain? AudioProcessing { get; set; }
}