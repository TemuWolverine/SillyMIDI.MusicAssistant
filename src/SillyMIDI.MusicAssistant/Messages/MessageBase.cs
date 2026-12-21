using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SillyMIDI.MusicAssistant.Messages;

/// <summary>
/// Base envelope for all Music Assistant command messages.
/// Arguments are buffered in typed slots for single-pass, trim/AOT-safe UTF-8 serialization
/// and lazily materialized into <see cref="Args"/> only if accessed directly.
/// </summary>
public abstract class MessageBase(string command)
{
    private enum MessageArgKind : byte
    {
        String,
        Bool,
        Int,
        Long,
        Double,
        JsonElement,
        Typed
    }

    private readonly struct MessageArg
    {
        public readonly string Name;
        public readonly MessageArgKind Kind;
        public readonly string? StringValue;
        public readonly long LongValue;
        public readonly double DoubleValue;
        public readonly JsonElement JsonElementValue;
        public readonly Action<Utf8JsonWriter>? WriteAction;

        private MessageArg(
            string name,
            MessageArgKind kind,
            string? stringValue = null,
            long longValue = 0,
            double doubleValue = 0,
            JsonElement jsonElementValue = default,
            Action<Utf8JsonWriter>? writeAction = null)
        {
            Name = name;
            Kind = kind;
            StringValue = stringValue;
            LongValue = longValue;
            DoubleValue = doubleValue;
            JsonElementValue = jsonElementValue;
            WriteAction = writeAction;
        }

        public static MessageArg ForString(string name, string value) => new(name, MessageArgKind.String, stringValue: value);
        public static MessageArg ForBool(string name, bool value) => new(name, MessageArgKind.Bool, longValue: value ? 1 : 0);
        public static MessageArg ForInt(string name, int value) => new(name, MessageArgKind.Int, longValue: value);
        public static MessageArg ForLong(string name, long value) => new(name, MessageArgKind.Long, longValue: value);
        public static MessageArg ForDouble(string name, double value) => new(name, MessageArgKind.Double, doubleValue: value);
        public static MessageArg ForJsonElement(string name, JsonElement value) => new(name, MessageArgKind.JsonElement, jsonElementValue: value);
        public static MessageArg ForTyped(string name, Action<Utf8JsonWriter> writeAction) => new(name, MessageArgKind.Typed, writeAction: writeAction);

        public void WriteValue(Utf8JsonWriter writer)
        {
            switch (Kind)
            {
                case MessageArgKind.String:
                    writer.WriteStringValue(StringValue);
                    break;
                case MessageArgKind.Bool:
                    writer.WriteBooleanValue(LongValue != 0);
                    break;
                case MessageArgKind.Int:
                    writer.WriteNumberValue((int)LongValue);
                    break;
                case MessageArgKind.Long:
                    writer.WriteNumberValue(LongValue);
                    break;
                case MessageArgKind.Double:
                    writer.WriteNumberValue(DoubleValue);
                    break;
                case MessageArgKind.JsonElement:
                    JsonElementValue.WriteTo(writer);
                    break;
                case MessageArgKind.Typed:
                    WriteAction!(writer);
                    break;
            }
        }
    }

    private static long _nextMessageId;

    private List<MessageArg>? _fastArgs;
    private Dictionary<string, JsonElement>? _args;

    [JsonPropertyName("args")]
    public Dictionary<string, JsonElement>? Args
    {
        get
        {
            if (_fastArgs is { Count: > 0 } fastArgs)
            {
                var dict = _args ?? new Dictionary<string, JsonElement>(fastArgs.Count, StringComparer.Ordinal);
                var buffer = new ArrayBufferWriter<byte>(128);
                foreach (var arg in fastArgs)
                {
                    if (arg.Kind == MessageArgKind.JsonElement)
                    {
                        dict[arg.Name] = arg.JsonElementValue;
                    }
                    else
                    {
                        buffer.Clear();
                        using (var writer = new Utf8JsonWriter(buffer))
                        {
                            arg.WriteValue(writer);
                        }
                        using var doc = JsonDocument.Parse(buffer.WrittenMemory);
                        dict[arg.Name] = doc.RootElement.Clone();
                    }
                }

                fastArgs.Clear();
                _args = dict;
            }

            return _args;
        }
        set
        {
            _fastArgs?.Clear();
            _args = value;
        }
    }

    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = Interlocked.Increment(ref _nextMessageId).ToString(CultureInfo.InvariantCulture);

    [JsonPropertyName("command")]
    public string Command { get; set; } = command;

    /// <summary>
    /// Adds a string argument without allocating an intermediate <see cref="JsonDocument"/>.
    /// </summary>
    public MessageBase SetArg(string name, string value)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.String);
            return this;
        }
        SetFastArg(MessageArg.ForString(name, value));
        return this;
    }

    /// <summary>
    /// Adds a boolean argument without allocating an intermediate <see cref="JsonDocument"/>.
    /// </summary>
    public MessageBase SetArg(string name, bool value)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.Boolean);
            return this;
        }
        SetFastArg(MessageArg.ForBool(name, value));
        return this;
    }

    /// <summary>
    /// Adds a 32-bit integer argument without allocating an intermediate <see cref="JsonDocument"/>.
    /// </summary>
    public MessageBase SetArg(string name, int value)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.Int32);
            return this;
        }
        SetFastArg(MessageArg.ForInt(name, value));
        return this;
    }

    /// <summary>
    /// Adds a 64-bit integer argument without allocating an intermediate <see cref="JsonDocument"/>.
    /// </summary>
    public MessageBase SetArg(string name, long value)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.Int64);
            return this;
        }
        SetFastArg(MessageArg.ForLong(name, value));
        return this;
    }

    /// <summary>
    /// Adds a double-precision floating-point argument without allocating an intermediate <see cref="JsonDocument"/>.
    /// </summary>
    public MessageBase SetArg(string name, double value)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, MusicAssistantJsonContext.Default.Double);
            return this;
        }
        SetFastArg(MessageArg.ForDouble(name, value));
        return this;
    }

    /// <summary>
    /// Adds a strongly typed argument using the supplied source-generated <see cref="JsonTypeInfo{T}"/>.
    /// </summary>
    public MessageBase SetArg<T>(string name, T value, JsonTypeInfo<T> typeInfo)
    {
        if (_args is not null)
        {
            _args[name] = JsonSerializer.SerializeToElement(value, typeInfo);
            return this;
        }

        SetFastArg(MessageArg.ForTyped(name, writer => JsonSerializer.Serialize(writer, value, typeInfo)));
        return this;
    }

    /// <summary>
    /// Adds a pre-serialized <see cref="JsonElement"/> argument.
    /// </summary>
    public MessageBase SetArg(string name, JsonElement value)
    {
        if (_args is not null)
        {
            _args[name] = value;
            return this;
        }

        SetFastArg(MessageArg.ForJsonElement(name, value));
        return this;
    }

    private void SetFastArg(in MessageArg arg)
    {
        _fastArgs ??= new List<MessageArg>(4);
        for (var i = 0; i < _fastArgs.Count; i++)
        {
            if (string.Equals(_fastArgs[i].Name, arg.Name, StringComparison.Ordinal))
            {
                _fastArgs[i] = arg;
                return;
            }
        }
        _fastArgs.Add(arg);
    }

    private void EnsureKnownMessageType()
    {
        if (this is not Message and not Auth)
        {
            throw new NotSupportedException($"Message type '{GetType().FullName}' is not registered in {nameof(MusicAssistantJsonContext)}.");
        }
    }

    private void WriteTo(Utf8JsonWriter writer)
    {
        writer.WriteStartObject();

        if (_fastArgs is { Count: > 0 } fastArgs)
        {
            writer.WritePropertyName("args"u8);
            writer.WriteStartObject();
            foreach (var arg in fastArgs)
            {
                writer.WritePropertyName(arg.Name);
                arg.WriteValue(writer);
            }
            writer.WriteEndObject();
        }
        else if (_args is not null)
        {
            writer.WritePropertyName("args"u8);
            writer.WriteStartObject();
            foreach (var kv in _args)
            {
                writer.WritePropertyName(kv.Key);
                kv.Value.WriteTo(writer);
            }
            writer.WriteEndObject();
        }

        writer.WriteString("message_id"u8, MessageId);
        writer.WriteString("command"u8, Command);
        writer.WriteEndObject();
    }

    /// <summary>
    /// Serializes this message directly to UTF-8 bytes in a single pass (trim/AOT-safe).
    /// </summary>
    public byte[] ToUtf8Bytes()
    {
        EnsureKnownMessageType();
        var buffer = new ArrayBufferWriter<byte>(256);
        using (var writer = new Utf8JsonWriter(buffer))
        {
            WriteTo(writer);
        }
        return buffer.WrittenSpan.ToArray();
    }

    /// <summary>
    /// Serializes this message directly to a JSON string in a single pass (trim/AOT-safe).
    /// </summary>
    public string ToJson()
    {
        EnsureKnownMessageType();
        var buffer = new ArrayBufferWriter<byte>(256);
        using (var writer = new Utf8JsonWriter(buffer))
        {
            WriteTo(writer);
        }
        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
