#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(ChannelLayoutJsonConverter))]
public enum ChannelLayout
{
    Unknown,
    Stereo,
    Layout1_1,
    Layout2_1,
    Layout3_0,
    Layout3_1,
    Layout4_0,
    Layout4_1,
    Layout5_0,
    Layout5_1,
    Layout7_1,
}

internal sealed class ChannelLayoutJsonConverter : JsonConverter<ChannelLayout>
{
    public override ChannelLayout Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() switch
            {
                "stereo" => ChannelLayout.Stereo,
                "1.1" => ChannelLayout.Layout1_1,
                "2.1" => ChannelLayout.Layout2_1,
                "3.0" => ChannelLayout.Layout3_0,
                "3.1" => ChannelLayout.Layout3_1,
                "4.0" => ChannelLayout.Layout4_0,
                "4.1" => ChannelLayout.Layout4_1,
                "5.0" => ChannelLayout.Layout5_0,
                "5.1" => ChannelLayout.Layout5_1,
                "7.1" => ChannelLayout.Layout7_1,
                "unknown" => ChannelLayout.Unknown,
                _ => ChannelLayout.Unknown
            };
        }
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var num))
        {
            return num.ToString(System.Globalization.CultureInfo.InvariantCulture) switch
            {
                "stereo" => ChannelLayout.Stereo,
                "1.1" => ChannelLayout.Layout1_1,
                "2.1" => ChannelLayout.Layout2_1,
                "3.0" => ChannelLayout.Layout3_0,
                "3.1" => ChannelLayout.Layout3_1,
                "4.0" => ChannelLayout.Layout4_0,
                "4.1" => ChannelLayout.Layout4_1,
                "5.0" => ChannelLayout.Layout5_0,
                "5.1" => ChannelLayout.Layout5_1,
                "7.1" => ChannelLayout.Layout7_1,
                "unknown" => ChannelLayout.Unknown,
                _ => ChannelLayout.Unknown
            };
        }
        return ChannelLayout.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, ChannelLayout value, JsonSerializerOptions options)
    {
        var text = value switch
        {
            ChannelLayout.Stereo => "stereo",
            ChannelLayout.Layout1_1 => "1.1",
            ChannelLayout.Layout2_1 => "2.1",
            ChannelLayout.Layout3_0 => "3.0",
            ChannelLayout.Layout3_1 => "3.1",
            ChannelLayout.Layout4_0 => "4.0",
            ChannelLayout.Layout4_1 => "4.1",
            ChannelLayout.Layout5_0 => "5.0",
            ChannelLayout.Layout5_1 => "5.1",
            ChannelLayout.Layout7_1 => "7.1",
            _ => "unknown"
        };
        writer.WriteStringValue(text);
    }
}
