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
    /// <summary>Return the current server time as UTC timestamp (seconds since epoch). Clients compare server-provided timestamps (such as `elapsed_time_last_updated`) against their own clock. Round-tripping this command lets a client estimate the offset between the two clocks and correct for it, so a device with an unsynced clock still renders playback progress and countdowns correctly.</summary>
    [ToRpc]
    public static async Task<doubleResponse> TimeAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.Time);
        return await SendAsync<doubleResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
