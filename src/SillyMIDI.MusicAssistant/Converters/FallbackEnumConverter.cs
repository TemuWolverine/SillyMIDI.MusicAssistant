using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace SillyMIDI.MusicAssistant.Converters;

/// <summary>
/// Trim- and AOT-safe generic enum converter that falls back to <c>default(TEnum)</c> (typically <c>Unknown</c>)
/// when encountering unrecognized strings. Uses <c>snake_case</c> for JSON output.
/// </summary>
public partial class FallbackEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    [GeneratedRegex("([a-z0-9])([A-Z])")]
    private static partial Regex PascalCaseToSnakeCaseRegex();

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var value = reader.GetString();
            if (string.IsNullOrEmpty(value))
                return default;

            if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var directResult))
                return directResult;

            var pascalCase = ConvertSnakeCaseToPascalCase(value);
            if (Enum.TryParse<TEnum>(pascalCase, ignoreCase: true, out var pascalResult))
                return pascalResult;

            return default;
        }

        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var intValue))
        {
            if (Enum.TryParse<TEnum>(intValue.ToString(System.Globalization.CultureInfo.InvariantCulture), out var numResult) &&
                Enum.IsDefined(numResult))
            {
                return numResult;
            }
        }

        return default;
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        var snakeCase = ConvertPascalCaseToSnakeCase(value.ToString());
        writer.WriteStringValue(snakeCase);
    }

    private static string ConvertSnakeCaseToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;

        var parts = snakeCase.Split('_');
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length > 0)
            {
                parts[i] = char.ToUpperInvariant(parts[i][0]) +
                           (parts[i].Length > 1 ? parts[i][1..].ToLowerInvariant() : string.Empty);
            }
        }
        return string.Concat(parts);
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
