using SillyMIDI.MusicAssistant.Models;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Root client interface for communicating with a Music Assistant server over WebSocket and/or HTTP RPC/REST.
/// </summary>
public interface IMusicAssistantClient : IAsyncDisposable, IDisposable
{
    /// <summary>Gets the normalized base URI of the Music Assistant server, or <c>null</c> if not yet configured.</summary>
    Uri? BaseUri { get; }

    /// <summary>Gets the current authentication token, if set.</summary>
    string? GetToken();

    /// <summary>Sets the authentication token and propagates it to active connections.</summary>
    void SetToken(string token);

    /// <summary>Sets the server base URL (preserving scheme and reverse-proxy path prefixes).</summary>
    void SetBaseUrl(string baseUrl);

    /// <summary>Sets the server base URI (preserving scheme and reverse-proxy path prefixes).</summary>
    void SetBaseUri(Uri baseUri);

    /// <summary>Gets or creates the HTTP RPC client.</summary>
    MusicAssistantClientRpc WithRpc();

    /// <summary>Gets or creates the WebSocket client.</summary>
    MusicAssistantClientWs WithWs();

    /// <summary>Resolves a proxied or remote image URL for a media item using the configured scheme and base path.</summary>
    string? GetImageUrl(MediaItemBase? item, int size = 256);

    /// <summary>Resolves a proxied or remote image URL for an <see cref="Image"/> using the configured scheme and base path.</summary>
    string? GetImageUrl(Image? image, int size = 256);

    /// <summary>Resolves a proxied or remote image URL for <see cref="CurrentMedia"/> using the configured scheme and base path.</summary>
    string? GetImageUrl(CurrentMedia? media, int size = 256);
}
