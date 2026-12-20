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
    /// <summary>Return analysis-coverage health counts for an AA provider.</summary>
    [ToRpc]
    public static async Task<AudioAnalysisCoverageResponse> AudioAnalysisCoverageAsync(this MusicAssistantClientWs c, string aaDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AudioAnalysisCoverage);
        m.AddRequired("aa_domain", aaDomain);
        return await SendAsync<AudioAnalysisCoverageResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return recorded analysis failures, optionally filtered by AA provider domain.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> AudioAnalysisFailuresAsync(this MusicAssistantClientWs c, string? aaDomain = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AudioAnalysisFailures);
        m.Add("aa_domain", aaDomain);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete recorded failures matching the given filters; returns the number deleted. At least one filter is required; a call with all filters None deletes nothing.</summary>
    [ToRpc]
    public static async Task<CountResponse> AudioAnalysisFailuresClearAsync(this MusicAssistantClientWs c, string? itemId = null, string? provider = null, string? aaDomain = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AudioAnalysisFailuresClear);
        m.Add("item_id", itemId);
        m.Add("provider", provider);
        m.Add("aa_domain", aaDomain);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the RMS energy waveform for a track, or None when no analysis exists. The waveform is a fixed array of 1800 bins (normalized 0.0-1.0) evenly covering the track duration. Values come from the Smart Fades AA provider when available, falling back to any other AA provider that stored RMS energy.</summary>
    [ToRpc]
    public static async Task<AnalysisWaveResponse> AudioAnalysisWaveFormAsync(this MusicAssistantClientWs c, string itemId, string providerInstanceIdOrDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AudioAnalysisWaveForm);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider_instance_id_or_domain", providerInstanceIdOrDomain);
        return await SendAsync<AnalysisWaveResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
