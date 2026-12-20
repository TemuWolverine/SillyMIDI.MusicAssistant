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
    /// <summary>Return what the Marketplace suggests the calling user adds, and why. Only providers the user may add and has not set up are suggested. Providers of the community catalog are only suggested to a user who manages the server, while the community catalog is enabled.</summary>
    [ToRpc]
    public static async Task<CatalogRecommendationListResponse> CatalogRecommendationsAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.CatalogRecommendations);
        return await SendAsync<CatalogRecommendationListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
