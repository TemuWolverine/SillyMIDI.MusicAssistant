using System.Buffers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SillyMIDI.MusicAssistant.Converters;
using SillyMIDI.MusicAssistant.Events;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant;

public partial class MusicAssistantClientWs
{
    private static LoginResults? TryParseAuthLoginResponse(ReadOnlySpan<byte> utf8Json, string expectedMessageId, string command, string wsUrl)
    {
        var envelope = ScanEnvelope(utf8Json);
        if (!string.Equals(envelope.MessageId, expectedMessageId, StringComparison.Ordinal))
        {
            return null;
        }

        if (envelope.HasErrorCode)
        {
            var errorDetails = ResolveErrorDetails(in envelope, utf8Json);
            return new LoginResults
            {
                Success = false,
                Error = errorDetails ?? $"Music Assistant command '{command}' failed (error {envelope.ErrorCode})."
            };
        }

        var authResp = JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.AuthResponse);
        if (authResp?.Result is null)
        {
            return new LoginResults { Success = false, Error = "No response from server." };
        }

        if (!authResp.Result.Success)
        {
            return new LoginResults
            {
                Success = false,
                Error = authResp.Result.Error ?? "Authentication failed."
            };
        }

        return new LoginResults
        {
            Success = true,
            Credentials = new MusicAssistantCredentials
            {
                Token = authResp.Result.AccessToken,
                BaseUrl = wsUrl
            }
        };
    }

    internal static bool ParseAuthResult(ReadOnlySpan<byte> utf8Json)
    {
        if (utf8Json.IsEmpty)
            return false;

        try
        {
            var reader = new Utf8JsonReader(utf8Json);
            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
                return false;

            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType != JsonTokenType.PropertyName)
                    continue;

                var isResult = reader.ValueTextEquals("result"u8);
                if (!reader.Read())
                    return false;

                if (!isResult)
                {
                    reader.Skip();
                    continue;
                }

                if (reader.TokenType == JsonTokenType.True)
                    return true;

                if (reader.TokenType == JsonTokenType.False || reader.TokenType == JsonTokenType.Null)
                    return false;

                if (reader.TokenType == JsonTokenType.StartObject)
                {
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                    {
                        if (reader.TokenType != JsonTokenType.PropertyName)
                            continue;

                        var isAuthenticated = reader.ValueTextEquals("authenticated"u8);
                        if (!reader.Read())
                            return false;

                        if (isAuthenticated)
                        {
                            if (reader.TokenType == JsonTokenType.False)
                                return false;
                            if (reader.TokenType == JsonTokenType.True)
                                return true;
                        }

                        reader.Skip();
                    }
                    return true;
                }

                return false;
            }

            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    internal void ProcessIncomingMessage(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        var byteCount = Encoding.UTF8.GetByteCount(text);
        if (byteCount <= 4096)
        {
            Span<byte> stackBytes = stackalloc byte[byteCount];
            var written = Encoding.UTF8.GetBytes(text, stackBytes);
            ProcessIncomingMessage(stackBytes[..written]);
        }
        else
        {
            var rented = ArrayPool<byte>.Shared.Rent(byteCount);
            try
            {
                var written = Encoding.UTF8.GetBytes(text, rented);
                ProcessIncomingMessage(rented.AsSpan(0, written));
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    internal void ProcessIncomingMessage(ReadOnlySpan<byte> utf8Json)
    {
        EnvelopeInfo envelope;
        try
        {
            envelope = ScanEnvelope(utf8Json);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse incoming WebSocket JSON.");
            return;
        }

        if (!envelope.IsObject)
            return;

        // Server greeting (contains server_id and no message_id).
        if (envelope.MessageId is null && envelope.HasServerId)
        {
            try
            {
                ServerInfo = JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.ServerInfo);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize ServerInfo greeting.");
            }
            return;
        }

        // Command response routing (supports error frames and partial: true chunk accumulation).
        if (envelope.MessageId is not null && _pending.TryGetValue(envelope.MessageId, out var pending))
        {
            if (envelope.HasErrorCode)
            {
                _pending.TryRemove(envelope.MessageId, out _);
                var errorDetails = ResolveErrorDetails(in envelope, utf8Json);
                var message = !string.IsNullOrWhiteSpace(errorDetails)
                    ? $"Music Assistant command '{pending.Command}' failed (error {envelope.ErrorCode}): {errorDetails}"
                    : $"Music Assistant command '{pending.Command}' failed (error {envelope.ErrorCode}).";
                pending.OnError(new MusicAssistantException(message, pending.Command, envelope.ErrorCode, errorDetails));
                return;
            }

            if (envelope.IsPartial)
            {
                if (!AppendPartialResult(pending, envelope.MessageId, utf8Json, envelope.ResultArrayStart, envelope.ResultArrayEnd))
                {
                    _pending.TryRemove(envelope.MessageId, out _);
                    pending.PartialBuffer = null;
                    pending.OnError(new InvalidDataException($"Accumulated partial WebSocket response exceeded limit of {MaxIncomingMessageBytes} bytes."));
                }
                return;
            }

            _pending.TryRemove(envelope.MessageId, out _);

            if (pending.PartialBuffer is not null)
            {
                if (!AppendPartialResult(pending, envelope.MessageId, utf8Json, envelope.ResultArrayStart, envelope.ResultArrayEnd))
                {
                    pending.PartialBuffer = null;
                    pending.OnError(new InvalidDataException($"Accumulated partial WebSocket response exceeded limit of {MaxIncomingMessageBytes} bytes."));
                    return;
                }
                pending.PartialBuffer.Write(PartialSuffix);
                pending.OnComplete(pending.PartialBuffer.WrittenSpan);
                return;
            }

            pending.OnComplete(utf8Json);
            return;
        }

        // Server event dispatch.
        if (envelope.EventName is not null)
        {
            DispatchEvent(utf8Json, envelope.EventName, envelope.ObjectId, envelope.QueueTimeData);
        }
    }

    private static bool AppendPartialResult(
        PendingRequest pending,
        string messageId,
        ReadOnlySpan<byte> utf8Json,
        int arrayStart,
        int arrayEnd)
    {
        if (pending.PartialBuffer is null)
        {
            var writerBuffer = new ArrayBufferWriter<byte>(Math.Max(4096, utf8Json.Length * 2));
            writerBuffer.Write(PartialPrefixStart);
            writerBuffer.Write("\""u8);
            writerBuffer.Write(JsonEncodedText.Encode(messageId).EncodedUtf8Bytes);
            writerBuffer.Write("\""u8);
            writerBuffer.Write(PartialPrefixEnd);
            pending.PartialBuffer = writerBuffer;
        }

        if (arrayStart < 0 || arrayEnd <= arrayStart + 1)
            return true;

        var interior = utf8Json.Slice(arrayStart + 1, arrayEnd - arrayStart - 2).Trim(" \t\r\n"u8);
        if (interior.IsEmpty)
            return true;

        var separatorBytes = pending.HasPartialElements ? 1 : 0;
        var remainingCapacity = MaxIncomingMessageBytes - separatorBytes - PartialSuffix.Length - pending.PartialBuffer.WrittenCount;
        if (interior.Length > remainingCapacity)
            return false;

        if (pending.HasPartialElements)
        {
            pending.PartialBuffer.Write(","u8);
        }
        pending.PartialBuffer.Write(interior);
        pending.HasPartialElements = true;
        return true;
    }

    private void DispatchEvent(ReadOnlySpan<byte> utf8Json, string eventName, string? objectId, float? queueTimeData)
    {
        try
        {
            var eventType = FallbackEnumConverter<EventType>.Parse(eventName);

            // Fast path for high-frequency queue_time_updated ticks: zero JsonSerializer call.
            if (eventType == EventType.QueueTimeUpdated && queueTimeData.HasValue)
            {
                PublishEvent(new PlayerQueueTimeUpdatedEventResponse
                {
                    EventName = EventType.QueueTimeUpdated,
                    ObjectId = objectId,
                    Data = queueTimeData.Value
                });
                return;
            }

            BaseEventResponse? typed = eventType switch
            {
                EventType.MediaItemAdded or EventType.MediaItemUpdated or EventType.MediaItemDeleted
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.MediaItemEventResponse),
                EventType.MediaItemPlayed
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.MediaItemEvent2Response),
                EventType.PlayerAdded or EventType.PlayerUpdated or EventType.PlayerRemoved
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerEventResponse),
                EventType.PlayerConfigUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerConfigEventResponse),
                EventType.QueueAdded or EventType.QueueUpdated or EventType.QueueItemsUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerQueueEventResponse),
                EventType.QueueTimeUpdated
                    => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.PlayerQueueTimeUpdatedEventResponse),
                _ => JsonSerializer.Deserialize(utf8Json, MusicAssistantJsonContext.Default.BaseEventResponse)
            };

            if (typed is not null)
            {
                PublishEvent(typed);
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize Music Assistant event payload '{EventName}'.", eventName);
        }
    }

    private void PublishEvent(BaseEventResponse ev)
    {
        _events.OnNext(ev, ex => _logger.LogError(ex, "Unhandled exception in WebSocket event subscriber."));
    }

    private struct EnvelopeInfo
    {
        public bool IsObject;
        public string? MessageId;
        public bool HasServerId;
        public bool HasErrorCode;
        public int? ErrorCode;
        public string? ErrorDetails;
        public int DetailsStart;
        public int DetailsLength;
        public bool IsPartial;
        public string? EventName;
        public string? ObjectId;
        public float? QueueTimeData;
        public int ResultArrayStart;
        public int ResultArrayEnd;
    }

    private static EnvelopeInfo ScanEnvelope(ReadOnlySpan<byte> utf8Json)
    {
        var info = new EnvelopeInfo
        {
            ResultArrayStart = -1,
            ResultArrayEnd = -1
        };

        var reader = new Utf8JsonReader(utf8Json);
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
            return info;

        info.IsObject = true;

        while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
                continue;

            if (reader.ValueTextEquals("message_id"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.MessageId = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("server_id"u8))
            {
                if (!reader.Read()) break;
                info.HasServerId = true;
                reader.Skip();
            }
            else if (reader.ValueTextEquals("error_code"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType != JsonTokenType.Null)
                {
                    info.HasErrorCode = true;
                    if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var code))
                        info.ErrorCode = code;
                    else
                        reader.Skip();
                }
            }
            else if (reader.ValueTextEquals("details"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                {
                    info.ErrorDetails = reader.GetString();
                }
                else
                {
                    var start = (int)reader.TokenStartIndex;
                    reader.Skip();
                    var end = (int)reader.BytesConsumed;
                    info.DetailsStart = start;
                    info.DetailsLength = end - start;
                }
            }
            else if (reader.ValueTextEquals("partial"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.True)
                    info.IsPartial = true;
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("event"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.EventName = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("object_id"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.String)
                    info.ObjectId = reader.GetString();
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("data"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.Number && reader.TryGetSingle(out var floatVal))
                    info.QueueTimeData = floatVal;
                else
                    reader.Skip();
            }
            else if (reader.ValueTextEquals("result"u8))
            {
                if (!reader.Read()) break;
                if (reader.TokenType == JsonTokenType.StartArray)
                {
                    info.ResultArrayStart = (int)reader.TokenStartIndex;
                    reader.Skip();
                    info.ResultArrayEnd = (int)reader.BytesConsumed;
                }
                else
                {
                    reader.Skip();
                }
            }
            else
            {
                if (!reader.Read()) break;
                reader.Skip();
            }
        }

        return info;
    }

    private static string? ResolveErrorDetails(in EnvelopeInfo envelope, ReadOnlySpan<byte> utf8Json)
    {
        if (envelope.ErrorDetails is not null)
            return envelope.ErrorDetails;

        if (envelope.DetailsLength > 0)
            return Encoding.UTF8.GetString(utf8Json.Slice(envelope.DetailsStart, envelope.DetailsLength));

        return null;
    }
}
