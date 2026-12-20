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
    /// <summary>Dismiss the notice of an installed community provider; nothing happens when it has none.</summary>
    [ToRpc]
    public static Task CommunityCatalogDismissNoticeAsync(this MusicAssistantClientWs c, string domain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogDismissNotice);
        m.AddRequired("domain", domain);
        return SendCommandAsync(c, m, cancellationToken);
    }

    /// <summary>Install the latest version of a provider the community catalog offers. Its enabled settings entries load; no new one is created, the provider is added the usual way. A refused or failed install leaves the installed providers as they were.</summary>
    [ToRpc]
    public static Task<CommunityProviderResponse> CommunityCatalogInstallAsync(this MusicAssistantClientWs c, string domain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogInstall);
        m.AddRequired("domain", domain);
        return SendAsync<CommunityProviderResponse>(c, m, cancellationToken);
    }

    /// <summary>Return the installed community providers and, while enabled, what the catalog offers.</summary>
    [ToRpc]
    public static Task<CommunityProviderListResponse> CommunityCatalogProvidersAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogProviders);
        return SendAsync<CommunityProviderListResponse>(c, m, cancellationToken);
    }

    /// <summary>Fetch the index of the community catalog now, and return its providers. :raises ResourceTemporarilyUnavailable: The index could not be fetched; the kept copy stays in use.</summary>
    [ToRpc]
    public static Task<CommunityProviderListResponse> CommunityCatalogRefreshAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogRefresh);
        return SendAsync<CommunityProviderListResponse>(c, m, cancellationToken);
    }

    /// <summary>Remove an installed community provider. Its settings entries stay, and are listed as entries without a provider.</summary>
    [ToRpc]
    public static Task CommunityCatalogRemoveAsync(this MusicAssistantClientWs c, string domain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogRemove);
        m.AddRequired("domain", domain);
        return SendCommandAsync(c, m, cancellationToken);
    }

    /// <summary>Update an installed community provider now, or every one that has an update on offer. An update that changes a Python package in use is finished by the next start of the server; until then the old version keeps running and the list says a restart is needed. A version this server went back from (`failed_version` in the list) is only installed again when asked for by domain. Returns the providers as `community_catalog/providers` does.</summary>
    [ToRpc]
    public static Task<CommunityProviderListResponse> CommunityCatalogUpdateAsync(this MusicAssistantClientWs c, string? domain = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CommunityCatalogUpdate);
        m.Add("domain", domain);
        return SendAsync<CommunityProviderListResponse>(c, m, cancellationToken);
    }

}
