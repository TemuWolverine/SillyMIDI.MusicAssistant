#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(FallbackEnumConverter<PlayerFeature>))]
public enum PlayerFeature
{
    Unknown,
    Power,
    VolumeSet,
    VolumeMute,
    Pause,
    SetMembers,
    MultiDeviceDsp,
    Seek,
    NextPrevious,
    PlayAnnouncement,
    Enqueue,
    SelectSoundMode,
    SelectSource,
    Options,
    GaplessPlayback,
    GaplessDifferentSamplerate,
    PlayMedia,
}
