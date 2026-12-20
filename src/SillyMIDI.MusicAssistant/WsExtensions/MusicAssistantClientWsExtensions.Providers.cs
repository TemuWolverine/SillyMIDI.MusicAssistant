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
    /// <summary>Return all loaded/running Providers (instances). Optionally filtered by ProviderType. Note that this only returns the music sources the current user may see.</summary>
    [ToRpc]
    public static Task<JsonElementResponse> ProvidersAsync(this MusicAssistantClientWs c, ProviderType? providerType = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.Providers);
        m.AddValue("provider_type", providerType, MusicAssistantJsonContext.Default.ProviderType);
        return SendAsync<JsonElementResponse>(c, m, cancellationToken);
    }

    /// <summary>Return a provider icon variant as a base64 data URI.</summary>
    [ToRpc]
    public static Task<StringResponse> ProvidersIconAsync(this MusicAssistantClientWs c, string provider, ProviderIconVariant? variant = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ProvidersIcon);
        m.AddRequired("provider", provider);
        m.AddValue("variant", variant, MusicAssistantJsonContext.Default.ProviderIconVariant);
        return SendAsync<StringResponse>(c, m, cancellationToken);
    }

    /// <summary>Run a menu action of a provider instance for a media item, as the calling user. Answers nothing, or the outcome to show the user (a message and/or a url to open once).</summary>
    [ToRpc]
    public static Task<ConfigActionResultResponse> ProvidersInvokeMenuActionAsync(this MusicAssistantClientWs c, string instanceId, string actionId, string uri, string? playerId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ProvidersInvokeMenuAction);
        m.AddRequired("instance_id", instanceId);
        m.AddRequired("action_id", actionId);
        m.AddRequired("uri", uri);
        m.Add("player_id", playerId);
        return SendAsync<ConfigActionResultResponse>(c, m, cancellationToken);
    }

    /// <summary>Return all Provider manifests.</summary>
    [ToRpc]
    public static Task<ProviderManifestResponse> ProvidersManifestsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ProvidersManifests);
        return SendAsync<ProviderManifestResponse>(c, m, cancellationToken);
    }

    /// <summary>Return Provider manifests of single provider(domain).</summary>
    [ToRpc]
    public static Task<SingleProviderManifestResponse> ProvidersManifestsGetAsync(this MusicAssistantClientWs c, string instanceIdOrDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ProvidersManifestsGet);
        m.AddRequired("instance_id_or_domain", instanceIdOrDomain);
        return SendAsync<SingleProviderManifestResponse>(c, m, cancellationToken);
    }

    /// <summary>Open the page a provider instance declares in its manifest, for the calling user. Answers a fresh, short-lived address of the page, relative to the server's base url, that only serves the calling user while they may use the instance and hold the scope of the page. A client opens it in a new tab.</summary>
    [ToRpc]
    public static Task<StringResponse> ProvidersOpenPageAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ProvidersOpenPage);
        m.AddRequired("instance_id", instanceId);
        return SendAsync<StringResponse>(c, m, cancellationToken);
    }

}
