using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace SillyMIDI.MusicAssistant.Messages;

/// <summary>
/// Trim- and AOT-safe fluent builder for constructing Music Assistant <see cref="Message"/> payloads.
/// </summary>
public static class MessageBuilder
{
    public static Message Create(string command) => new(command);

    public static Message Add(this Message message, string name, string? value)
    {
        if (value is not null)
            message.SetArg(name, value, MusicAssistantJsonContext.Default.String);
        return message;
    }

    public static Message AddRequired(this Message message, string name, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return message.SetArg(name, value, MusicAssistantJsonContext.Default.String) is Message m ? m : message;
    }

    public static Message Add(this Message message, string name, bool value)
    {
        message.SetArg(name, value, MusicAssistantJsonContext.Default.Boolean);
        return message;
    }

    public static Message Add(this Message message, string name, bool? value)
    {
        if (value.HasValue)
            message.SetArg(name, value.Value, MusicAssistantJsonContext.Default.Boolean);
        return message;
    }

    public static Message Add(this Message message, string name, int value)
    {
        message.SetArg(name, value, MusicAssistantJsonContext.Default.Int32);
        return message;
    }

    public static Message Add(this Message message, string name, int? value)
    {
        if (value.HasValue)
            message.SetArg(name, value.Value, MusicAssistantJsonContext.Default.Int32);
        return message;
    }

    public static Message Add(this Message message, string name, long value)
    {
        message.SetArg(name, value, MusicAssistantJsonContext.Default.Int64);
        return message;
    }

    public static Message Add(this Message message, string name, long? value)
    {
        if (value.HasValue)
            message.SetArg(name, value.Value, MusicAssistantJsonContext.Default.Int64);
        return message;
    }

    public static Message Add(this Message message, string name, double value)
    {
        message.SetArg(name, value, MusicAssistantJsonContext.Default.Double);
        return message;
    }

    public static Message Add(this Message message, string name, double? value)
    {
        if (value.HasValue)
            message.SetArg(name, value.Value, MusicAssistantJsonContext.Default.Double);
        return message;
    }

    public static Message Add(this Message message, string name, JsonElement value)
    {
        message.SetArg(name, value);
        return message;
    }

    public static Message Add(this Message message, string name, JsonElement? value)
    {
        if (value.HasValue)
            message.SetArg(name, value.Value);
        return message;
    }

    public static Message Add<T>(this Message message, string name, T? value, JsonTypeInfo<T> typeInfo)
    {
        if (value is not null)
            message.SetArg(name, value, typeInfo);
        return message;
    }

    public static Message AddValue<T>(this Message message, string name, T? value, JsonTypeInfo<T> typeInfo) where T : struct
    {
        if (value.HasValue)
            message.SetArg(name, value.Value, typeInfo);
        return message;
    }

    /// <summary>
    /// Converts a limited set of primitive/JSON values into a <see cref="JsonElement"/> without reflection.
    /// </summary>
    internal static bool TryToJsonElement(object? value, out JsonElement element)
    {
        switch (value)
        {
            case null:
                element = default;
                return false;
            case JsonElement je:
                element = je;
                return true;
            case string s:
                element = JsonSerializer.SerializeToElement(s, MusicAssistantJsonContext.Default.String);
                return true;
            case bool b:
                element = JsonSerializer.SerializeToElement(b, MusicAssistantJsonContext.Default.Boolean);
                return true;
            case int i:
                element = JsonSerializer.SerializeToElement(i, MusicAssistantJsonContext.Default.Int32);
                return true;
            case long l:
                element = JsonSerializer.SerializeToElement(l, MusicAssistantJsonContext.Default.Int64);
                return true;
            case double d:
                element = JsonSerializer.SerializeToElement(d, MusicAssistantJsonContext.Default.Double);
                return true;
            case float f:
                element = JsonSerializer.SerializeToElement((double)f, MusicAssistantJsonContext.Default.Double);
                return true;
            case IReadOnlyList<string> sl:
                element = JsonSerializer.SerializeToElement(sl is List<string> sList ? sList : sl.ToList(), MusicAssistantJsonContext.Default.ListString);
                return true;
            case IReadOnlyList<int> il:
                element = JsonSerializer.SerializeToElement(il is List<int> iList ? iList : il.ToList(), MusicAssistantJsonContext.Default.ListInt32);
                return true;
            case IReadOnlyDictionary<string, string> sd:
                element = JsonSerializer.SerializeToElement(
                    sd is Dictionary<string, string> dict ? dict : sd.ToDictionary(k => k.Key, v => v.Value),
                    MusicAssistantJsonContext.Default.DictionaryStringString);
                return true;
            case IReadOnlyDictionary<string, JsonElement> jd:
                element = JsonSerializer.SerializeToElement(
                    jd is Dictionary<string, JsonElement> jdict ? jdict : jd.ToDictionary(k => k.Key, v => v.Value),
                    MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
                return true;
            default:
                throw new NotSupportedException(
                    $"Argument of type '{value.GetType().FullName}' cannot be serialized without reflection. " +
                    $"Use the JsonElement overload of ExecuteCommandAsync or a strongly typed extension method.");
        }
    }
}
