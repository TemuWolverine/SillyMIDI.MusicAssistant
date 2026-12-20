#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(HighLowPassSlopeJsonConverter))]
public enum HighLowPassSlope
{
    Unknown,
    Db12,
    Db24,
    Db48,
}

internal sealed class HighLowPassSlopeJsonConverter : JsonConverter<HighLowPassSlope>
{
    public override HighLowPassSlope Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() switch
            {
                "12" => HighLowPassSlope.Db12,
                "24" => HighLowPassSlope.Db24,
                "48" => HighLowPassSlope.Db48,
                _ => HighLowPassSlope.Unknown
            };
        }
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var num))
        {
            return num.ToString(System.Globalization.CultureInfo.InvariantCulture) switch
            {
                "12" => HighLowPassSlope.Db12,
                "24" => HighLowPassSlope.Db24,
                "48" => HighLowPassSlope.Db48,
                _ => HighLowPassSlope.Unknown
            };
        }
        return HighLowPassSlope.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, HighLowPassSlope value, JsonSerializerOptions options)
    {
        var text = value switch
        {
            HighLowPassSlope.Db12 => "12",
            HighLowPassSlope.Db24 => "24",
            HighLowPassSlope.Db48 => "48",
            _ => "unknown"
        };
        writer.WriteStringValue(text);
    }
}
