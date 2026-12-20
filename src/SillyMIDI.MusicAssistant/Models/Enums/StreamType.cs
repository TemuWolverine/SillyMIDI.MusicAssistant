#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<StreamType>))]
public enum StreamType
{
    Unknown,
    Http,
    EncryptedHttp,
    Hls,
    Icy,
    Shoutcast,
    InBand,
    LocalFile,
    NamedPipe,
    OtherFfmpeg,
    Custom,
}
