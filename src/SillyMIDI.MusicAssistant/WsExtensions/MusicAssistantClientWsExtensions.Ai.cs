#nullable enable
using System.Text.Json;
using SillyMIDI.MusicAssistant.Generators.Attributes;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;
using SillyMIDI.MusicAssistant.Models.Enums;
using SillyMIDI.MusicAssistant.Responses;

namespace SillyMIDI.MusicAssistant.WsExtensions;

public static partial class MusicAssistantClientWsExtensions
{
    /// <summary>Return the available engines, of one kind or of all kinds.</summary>
    [ToRpc]
    public static async Task<EngineInfoListResponse> AiEnginesAsync(this MusicAssistantClientWs c, EngineKind? kind = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AiEngines);
        m.AddValue("kind", kind, MusicAssistantJsonContext.Default.EngineKind);
        return await SendAsync<EngineInfoListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return each engine setting of the core modules and providers, with its engine.</summary>
    [ToRpc]
    public static async Task<EngineUsageListResponse> AiUsageAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AiUsage);
        return await SendAsync<EngineUsageListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
