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
    /// <summary>Return all registered dashboard endpoints.</summary>
    [ToRpc]
    public static async Task<DashboardDeviceListResponse> DashboardDashboardsAsync(this MusicAssistantClientWs c, DashboardType? dashboard = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardDashboards);
        m.AddValue("dashboard", dashboard, MusicAssistantJsonContext.Default.DashboardType);
        return await SendAsync<DashboardDeviceListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a fully-qualified dashboard URL for a client to load itself.</summary>
    [ToRpc]
    public static async Task<StringResponse> DashboardGetUrlAsync(this MusicAssistantClientWs c, DashboardType dashboard, string? playerId = null, bool? preferLocal = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardGetUrl);
        m.Add("dashboard", dashboard, MusicAssistantJsonContext.Default.DashboardType);
        m.Add("player_id", playerId);
        m.Add("prefer_local", preferLocal);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Hide a Music Assistant dashboard from a registered dashboard endpoint.</summary>
    [ToRpc]
    public static async Task DashboardHideAsync(this MusicAssistantClientWs c, string dashboardId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardHide);
        m.AddRequired("dashboard_id", dashboardId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Register the calling client as a dashboard endpoint.</summary>
    [ToRpc]
    public static async Task DashboardRegisterAsync(this MusicAssistantClientWs c, string dashboardId, string name, List<DashboardType>? supportedTypes = null, string? providerDomainHint = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardRegister);
        m.AddRequired("dashboard_id", dashboardId);
        m.AddRequired("name", name);
        m.Add("supported_types", supportedTypes, MusicAssistantJsonContext.Default.ListDashboardType);
        m.Add("provider_domain_hint", providerDomainHint);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all active dashboard cast sessions.</summary>
    [ToRpc]
    public static async Task<DashboardSessionListResponse> DashboardSessionsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardSessions);
        return await SendAsync<DashboardSessionListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Show a Music Assistant dashboard on a registered dashboard endpoint.</summary>
    [ToRpc]
    public static async Task DashboardShowAsync(this MusicAssistantClientWs c, string dashboardId, DashboardType dashboard, string? playerId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardShow);
        m.AddRequired("dashboard_id", dashboardId);
        m.Add("dashboard", dashboard, MusicAssistantJsonContext.Default.DashboardType);
        m.Add("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Unregister a dashboard endpoint, dropping any active session for it.</summary>
    [ToRpc]
    public static async Task DashboardUnregisterAsync(this MusicAssistantClientWs c, string dashboardId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.DashboardUnregister);
        m.AddRequired("dashboard_id", dashboardId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

}
