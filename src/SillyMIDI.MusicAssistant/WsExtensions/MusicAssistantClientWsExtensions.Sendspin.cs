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
    /// <summary>Turn the measured arrival offsets into static delays and apply the ones MA can write. Every member of the session must be measured. The session keeps running, so the result can be measured again. A write that fails raises, and the delays written before it stay in place.</summary>
    [ToRpc]
    public static async Task<CalibrationResultResponse> SendspinCalibrationApplyMeasurementsAsync(this MusicAssistantClientWs c, Dictionary<string, double> offsetsMs, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationApplyMeasurements);
        m.Add("offsets_ms", offsetsMs, MusicAssistantJsonContext.Default.DictionaryStringDouble);
        return await SendAsync<CalibrationResultResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the players a calibration session can be run against. A speaker whose client does not accept a static delay is offered too, with ``adjustable`` false.</summary>
    [ToRpc]
    public static async Task<CalibrationPlayerListResponse> SendspinCalibrationEligiblePlayersAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationEligiblePlayers);
        return await SendAsync<CalibrationPlayerListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Keep the running session from timing out, without changing anything else. :raises ActionUnavailable: If no calibration session is running.</summary>
    [ToRpc]
    public static async Task<CalibrationSessionStateResponse> SendspinCalibrationKeepAliveAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationKeepAlive);
        return await SendAsync<CalibrationSessionStateResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the state of the running calibration session, or None if there is none.</summary>
    [ToRpc]
    public static async Task<CalibrationSessionStateResponse> SendspinCalibrationSessionAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationSession);
        return await SendAsync<CalibrationSessionStateResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Make one speaker of the running session audible and keep the others silent.</summary>
    [ToRpc]
    public static async Task<CalibrationSessionStateResponse> SendspinCalibrationSoloPlayerAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationSoloPlayer);
        m.AddRequired("player_id", playerId);
        return await SendAsync<CalibrationSessionStateResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start a calibration session over the given players. Every speaker is silenced and measured from a static delay of zero, and ``solo_player`` makes one audible. The session ends by itself when no command has driven it for a while.</summary>
    [ToRpc]
    public static async Task<CalibrationSessionStateResponse> SendspinCalibrationStartSessionAsync(this MusicAssistantClientWs c, List<string> playerIds, bool? force = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationStartSession);
        m.Add("player_ids", playerIds, MusicAssistantJsonContext.Default.ListString);
        m.Add("force", force);
        return await SendAsync<CalibrationSessionStateResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Stop the running calibration session and restore every speaker it took over. Does nothing when no session is running.</summary>
    [ToRpc]
    public static async Task SendspinCalibrationStopSessionAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinCalibrationStopSession);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Pair the built-in web player that minted the given pairing token.</summary>
    [ToRpc]
    public static async Task SendspinPairWebPlayerAsync(this MusicAssistantClientWs c, string pairingToken, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.SendspinPairWebPlayer);
        m.AddRequired("pairing_token", pairingToken);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

}
