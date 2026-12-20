#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<ProviderOffering>))]
public enum ProviderOffering
{
    Unknown,
    Artist,
    Album,
    Track,
    Playlist,
    Radio,
    Podcast,
    Audiobook,
    SoundEffect,
    AudioSource,
    Ai,
    Tts,
    Scrobble,
    Assistant,
    Visualizer,
    Recommendations,
    Fun,
}
