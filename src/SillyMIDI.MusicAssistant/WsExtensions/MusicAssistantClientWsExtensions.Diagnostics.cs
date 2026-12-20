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
    /// <summary>Return a full (sanitized) diagnostics report.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> DiagnosticsGetAsync(this MusicAssistantClientWs c, bool? includeLogTail = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DiagnosticsGet);
        m.Add("include_log_tail", includeLogTail);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
