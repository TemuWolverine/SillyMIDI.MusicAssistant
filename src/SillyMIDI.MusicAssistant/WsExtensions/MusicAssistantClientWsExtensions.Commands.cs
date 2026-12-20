using System.Text.Json;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Responses;

namespace SillyMIDI.MusicAssistant.WsExtensions;

public static partial class MusicAssistantClientWsExtensions
{
    /// <summary>
    /// Executes an arbitrary Music Assistant command using pre-serialized <see cref="JsonElement"/> arguments (100% trim/AOT-safe).
    /// </summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ExecuteCommandAsync(
        this MusicAssistantClientWs c,
        string command,
        IReadOnlyDictionary<string, JsonElement>? args = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command);

        var m = new Message(command);
        if (args is { Count: > 0 })
        {
            foreach (var kv in args)
            {
                m.SetArg(kv.Key, kv.Value);
            }
        }

        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Executes an arbitrary Music Assistant command with primitive/common arguments converted to <see cref="JsonElement"/> without reflection.
    /// </summary>
    public static Task<JsonElementResponse> ExecuteCommandAsync(
        this MusicAssistantClientWs c,
        string command,
        IReadOnlyDictionary<string, object?> args,
        CancellationToken cancellationToken = default)
    {
        Dictionary<string, JsonElement>? converted = null;
        if (args is { Count: > 0 })
        {
            converted = new Dictionary<string, JsonElement>(args.Count);
            foreach (var kv in args)
            {
                if (MessageBuilder.TryToJsonElement(kv.Value, out var element))
                {
                    converted[kv.Key] = element;
                }
            }
        }

        return c.ExecuteCommandAsync(command, converted, cancellationToken);
    }
}
