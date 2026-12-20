#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(AudioChannelJsonConverter))]
public enum AudioChannel
{
    Unknown,
    ALL,
    FL,
    FR,
}

internal sealed class AudioChannelJsonConverter : JsonConverter<AudioChannel>
{
    public override AudioChannel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() switch
            {
                "ALL" => AudioChannel.ALL,
                "FL" => AudioChannel.FL,
                "FR" => AudioChannel.FR,
                _ => AudioChannel.Unknown
            };
        }
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var num))
        {
            return num.ToString(System.Globalization.CultureInfo.InvariantCulture) switch
            {
                "ALL" => AudioChannel.ALL,
                "FL" => AudioChannel.FL,
                "FR" => AudioChannel.FR,
                _ => AudioChannel.Unknown
            };
        }
        return AudioChannel.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, AudioChannel value, JsonSerializerOptions options)
    {
        var text = value switch
        {
            AudioChannel.ALL => "ALL",
            AudioChannel.FL => "FL",
            AudioChannel.FR => "FR",
            _ => "unknown"
        };
        writer.WriteStringValue(text);
    }
}
