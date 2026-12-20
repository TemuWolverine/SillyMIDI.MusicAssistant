using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace SillyMIDI.MusicAssistant.Converters;

/// <summary>
/// Trim- and AOT-safe generic enum converter with precomputed lookup tables that falls back to
/// <c>default(TEnum)</c> (typically <c>Unknown</c>) when encountering unrecognized strings.
/// Uses <c>snake_case</c> for JSON output.
/// </summary>
public partial class FallbackEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex PascalCaseToSnakeCaseRegex();

    private static readonly FrozenDictionary<string, TEnum> ReadMap;
    private static readonly FrozenDictionary<long, TEnum> NumericMap;
    private static readonly FrozenDictionary<TEnum, JsonEncodedText> WriteMap;

    static FallbackEnumConverter()
    {
        var values = Enum.GetValues<TEnum>();
        var readDict = new Dictionary<string, TEnum>(values.Length * 2, StringComparer.OrdinalIgnoreCase);
        var numericDict = new Dictionary<long, TEnum>(values.Length);
        var writeDict = new Dictionary<TEnum, JsonEncodedText>(values.Length);

        foreach (var val in values)
        {
            var name = val.ToString();
            var snakeCase = ConvertPascalCaseToSnakeCase(name);

            readDict.TryAdd(name, val);
            readDict.TryAdd(snakeCase, val);

            var numericValue = ConvertToInt64(val);
            numericDict.TryAdd(numericValue, val);

            writeDict.TryAdd(val, JsonEncodedText.Encode(snakeCase));
        }

        ReadMap = readDict.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        NumericMap = numericDict.ToFrozenDictionary();
        WriteMap = writeDict.ToFrozenDictionary();
    }

    internal static TEnum Parse(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return default;

        return ReadMap.TryGetValue(value, out var result) ? result : default;
    }

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return Parse(reader.GetString());
        }

        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt64(out var longValue))
        {
            return NumericMap.TryGetValue(longValue, out var numResult) ? numResult : default;
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        if (WriteMap.TryGetValue(value, out var encoded))
        {
            writer.WriteStringValue(encoded);
            return;
        }

        writer.WriteStringValue(ConvertPascalCaseToSnakeCase(value.ToString()));
    }

    private static long ConvertToInt64(TEnum value)
    {
        return Type.GetTypeCode(typeof(TEnum)) switch
        {
            TypeCode.SByte => (sbyte)(object)value,
            TypeCode.Byte => (byte)(object)value,
            TypeCode.Int16 => (short)(object)value,
            TypeCode.UInt16 => (ushort)(object)value,
            TypeCode.Int32 => (int)(object)value,
            TypeCode.UInt32 => (uint)(object)value,
            TypeCode.Int64 => (long)(object)value,
            TypeCode.UInt64 => unchecked((long)(ulong)(object)value),
            _ => Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    private static string ConvertPascalCaseToSnakeCase(string pascalCase)
    {
        if (string.IsNullOrEmpty(pascalCase))
            return pascalCase;

        return PascalCaseToSnakeCaseRegex()
            .Replace(pascalCase, "$1_$2")
            .ToLowerInvariant();
    }
}
