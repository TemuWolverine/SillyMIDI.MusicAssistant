using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SillyMIDI.MusicAssistant.Messages;

/// <summary>
/// Base envelope for all Music Assistant command messages.
/// Arguments are stored as <see cref="JsonElement"/> values so serialization is 100% trim/AOT-safe.
/// </summary>
public abstract class MessageBase(string command)
{
    private static long _nextMessageId;

    [JsonPropertyName("args")]
    public Dictionary<string, JsonElement>? Args { get; set; }

    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = Interlocked.Increment(ref _nextMessageId).ToString(CultureInfo.InvariantCulture);

    [JsonPropertyName("command")]
    public string Command { get; set; } = command;

    /// <summary>
    /// Adds a strongly typed argument using the supplied source-generated <see cref="JsonTypeInfo{T}"/>.
    /// </summary>
    public MessageBase SetArg<T>(string name, T value, JsonTypeInfo<T> typeInfo)
    {
        Args ??= new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        Args[name] = JsonSerializer.SerializeToElement(value, typeInfo);
        return this;
    }

    /// <summary>
    /// Adds a pre-serialized <see cref="JsonElement"/> argument.
    /// </summary>
    public MessageBase SetArg(string name, JsonElement value)
    {
        Args ??= new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        Args[name] = value;
        return this;
    }

    /// <summary>
    /// Serializes this message directly to UTF-8 bytes using <see cref="MusicAssistantJsonContext"/> (trim/AOT-safe).
    /// </summary>
    public byte[] ToUtf8Bytes()
    {
        return this switch
        {
            Message msg => JsonSerializer.SerializeToUtf8Bytes(msg, MusicAssistantJsonContext.Default.Message),
            Auth auth => JsonSerializer.SerializeToUtf8Bytes(auth, MusicAssistantJsonContext.Default.Auth),
            _ => throw new NotSupportedException($"Message type '{GetType().FullName}' is not registered in {nameof(MusicAssistantJsonContext)}.")
        };
    }

    /// <summary>
    /// Serializes this message using <see cref="MusicAssistantJsonContext"/> (trim/AOT-safe).
    /// </summary>
    public string ToJson()
    {
        return this switch
        {
            Message msg => JsonSerializer.Serialize(msg, MusicAssistantJsonContext.Default.Message),
            Auth auth => JsonSerializer.Serialize(auth, MusicAssistantJsonContext.Default.Auth),
            _ => throw new NotSupportedException($"Message type '{GetType().FullName}' is not registered in {nameof(MusicAssistantJsonContext)}.")
        };
    }
}
