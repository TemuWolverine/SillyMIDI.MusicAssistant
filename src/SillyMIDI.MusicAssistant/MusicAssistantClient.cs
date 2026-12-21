using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Enums;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Primary entry point for interacting with a Music Assistant server over WebSocket and/or HTTP RPC/REST.
/// </summary>
public class MusicAssistantClient : IMusicAssistantClient
{
    /// <summary>
    /// Shared JSON serializer options for all Music Assistant operations. Trim/AOT-compatible with snake_case naming.
    /// </summary>
    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        TypeInfoResolver = MusicAssistantJsonContext.Default,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    private static readonly int[] SupportedImageSizes = [0, 80, 160, 256, 512, 1024];

    private readonly MusicAssistantClientOptions _options;
    private readonly ILoggerFactory _loggerFactory;
    private readonly object _connectionLock = new();
    private Uri? _baseUri;
    private string? _cachedRestBase;
    private string? _cachedWsUrl;
    private string? _token;
    private MusicAssistantClientRpc? _rpcConnection;
    private MusicAssistantClientWs? _wsConnection;
    private int _disposed;

    /// <inheritdoc />
    public Uri? BaseUri => _baseUri;

    /// <summary>Gets the configured options for this client.</summary>
    public MusicAssistantClientOptions Options => _options;

    /// <summary>Initializes a new unconfigured <see cref="MusicAssistantClient"/>.</summary>
    public MusicAssistantClient()
        : this(new MusicAssistantClientOptions())
    {
    }

    /// <summary>Initializes a new <see cref="MusicAssistantClient"/> targeting <paramref name="baseUrl"/>.</summary>
    public MusicAssistantClient(string baseUrl, MusicAssistantClientOptions? options = null)
        : this(options ?? new MusicAssistantClientOptions())
    {
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            SetBaseUrl(baseUrl);
        }
    }

    /// <summary>Initializes a new <see cref="MusicAssistantClient"/> targeting <paramref name="baseUri"/>.</summary>
    public MusicAssistantClient(Uri baseUri, MusicAssistantClientOptions? options = null)
        : this(options ?? new MusicAssistantClientOptions())
    {
        ArgumentNullException.ThrowIfNull(baseUri);
        SetBaseUri(baseUri);
    }

    /// <summary>Initializes a new <see cref="MusicAssistantClient"/> from <paramref name="options"/>.</summary>
    public MusicAssistantClient(MusicAssistantClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options;
        _loggerFactory = options.LoggerFactory ?? NullLoggerFactory.Instance;
        _token = options.Token;
        if (options.BaseUri is not null)
        {
            ApplyBaseUri(NormalizeBaseUri(options.BaseUri));
        }
    }

    /// <inheritdoc />
    public string? GetToken() => _token;

    /// <inheritdoc />
    public void SetToken(string token)
    {
        _token = token;
        _options.Token = token;
        _rpcConnection?.SetToken(token);
        _wsConnection?.SetToken(token);
    }

    /// <inheritdoc />
    public void SetBaseUrl(string baseUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUrl);
        var normalized = NormalizeBaseUri(baseUrl);
        ApplyBaseUri(normalized);
    }

    /// <inheritdoc />
    public void SetBaseUri(Uri baseUri)
    {
        ArgumentNullException.ThrowIfNull(baseUri);
        var normalized = NormalizeBaseUri(baseUri);
        ApplyBaseUri(normalized);
    }

    private void ApplyBaseUri(Uri normalized)
    {
        _baseUri = normalized;
        _options.BaseUri = normalized;

        var basePath = normalized.AbsolutePath.TrimEnd('/');
        _cachedRestBase = $"{normalized.Scheme}://{normalized.Authority}{basePath}";
        var wsScheme = normalized.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ? "wss" : "ws";
        _cachedWsUrl = $"{wsScheme}://{normalized.Authority}{basePath}/ws";

        _rpcConnection?.SetUrl(GetRpcUrl());
        _wsConnection?.SetUrl(GetWebSocketUrl());
    }

    /// <inheritdoc />
    public MusicAssistantClientRpc WithRpc()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        var existing = Volatile.Read(ref _rpcConnection);
        if (existing is not null)
        {
            return existing;
        }

        lock (_connectionLock)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
            if (_rpcConnection is null)
            {
                var rpc = new MusicAssistantClientRpc(this, GetRpcUrlOrEmpty(), _options);
                if (!string.IsNullOrEmpty(_token))
                {
                    rpc.SetToken(_token);
                }
                _rpcConnection = rpc;
            }
            return _rpcConnection;
        }
    }

    /// <inheritdoc />
    public MusicAssistantClientWs WithWs()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        var existing = Volatile.Read(ref _wsConnection);
        if (existing is not null)
        {
            return existing;
        }

        lock (_connectionLock)
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
            if (_wsConnection is null)
            {
                var ws = new MusicAssistantClientWs(this, GetWebSocketUrlOrEmpty(), _options, _loggerFactory.CreateLogger<MusicAssistantClientWs>());
                if (!string.IsNullOrEmpty(_token))
                {
                    ws.SetToken(_token);
                }
                _wsConnection = ws;
            }
            return _wsConnection;
        }
    }

    /// <summary>Gets the normalized HTTP(S) RPC endpoint URL (<c>{base}/api</c>).</summary>
    internal string GetRpcUrl() => GetRestUrl("api");

    /// <summary>Gets the normalized WS(S) endpoint URL (<c>{base}/ws</c>).</summary>
    internal string GetWebSocketUrl()
        => _cachedWsUrl ?? throw new InvalidOperationException("Base URL has not been configured.");

    /// <summary>Builds an HTTP(S) REST URL relative to the configured base URI (preserving reverse-proxy path prefixes).</summary>
    internal string GetRestUrl(string relativePath)
    {
        var restBase = _cachedRestBase ?? throw new InvalidOperationException("Base URL has not been configured.");
        var rel = relativePath.TrimStart('/');
        return $"{restBase}/{rel}";
    }

    private string GetRpcUrlOrEmpty() => _baseUri is null ? string.Empty : GetRpcUrl();
    private string GetWebSocketUrlOrEmpty() => _baseUri is null ? string.Empty : GetWebSocketUrl();

    /// <inheritdoc />
    public string? GetImageUrl(MediaItemBase? item, int size = 256)
    {
        if (item is null)
            return null;

        var image = item.Image;
        if (image is null && item.Metadata?.Images is { Count: > 0 } images)
        {
            image = images.FirstOrDefault(i => i.Type == ImageType.Thumb) ?? images[0];
        }

        return GetImageUrl(image, size);
    }

    /// <inheritdoc />
    public string? GetImageUrl(Image? image, int size = 256)
    {
        if (image is null || string.IsNullOrWhiteSpace(image.Path))
            return null;

        var path = image.Path.Trim();
        if (image.RemotelyAccessible &&
            Uri.TryCreate(path, UriKind.Absolute, out var absUri) &&
            (absUri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
             absUri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)))
        {
            return absUri.ToString();
        }

        if (_baseUri is null)
        {
            return Uri.TryCreate(path, UriKind.Absolute, out var fallbackUri) ? fallbackUri.ToString() : null;
        }

        var normalizedSize = NormalizeImageSize(size);
        if (!string.IsNullOrWhiteSpace(image.ProxyId))
        {
            return GetRestUrl($"imageproxy/{Uri.EscapeDataString(image.ProxyId.Trim())}?size={normalizedSize}");
        }

        var provider = string.IsNullOrWhiteSpace(image.Provider) ? "builtin" : image.Provider.Trim();
        return GetRestUrl($"imageproxy?path={Uri.EscapeDataString(path)}&provider={Uri.EscapeDataString(provider)}&size={normalizedSize}");
    }

    /// <inheritdoc />
    public string? GetImageUrl(CurrentMedia? media, int size = 256)
    {
        if (media is null || string.IsNullOrWhiteSpace(media.ImageUrl))
            return null;

        var url = media.ImageUrl.Trim();
        if (Uri.TryCreate(url, UriKind.Absolute, out var abs) &&
            (abs.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
             abs.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)))
        {
            return NormalizeProxySizeQuery(abs.ToString());
        }

        if (_baseUri is null)
            return null;

        return NormalizeProxySizeQuery(GetRestUrl(url));
    }

    /// <summary>Normalizes a string URL or host:port into a canonical HTTP/HTTPS base <see cref="Uri"/>.</summary>
    public static Uri NormalizeBaseUri(string urlOrHost)
    {
        var trimmed = urlOrHost.Trim();
        if (!trimmed.Contains("://", StringComparison.Ordinal))
        {
            trimmed = $"http://{trimmed}";
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException($"Invalid Music Assistant server URL: '{urlOrHost}'.", nameof(urlOrHost));
        }

        return NormalizeBaseUri(uri);
    }

    /// <summary>Normalizes a <see cref="Uri"/> (mapping ws→http and wss→https) while preserving authority and path prefix.</summary>
    public static Uri NormalizeBaseUri(Uri uri)
    {
        var scheme = uri.Scheme.ToLowerInvariant() switch
        {
            "ws" => Uri.UriSchemeHttp,
            "wss" => Uri.UriSchemeHttps,
            "http" => Uri.UriSchemeHttp,
            "https" => Uri.UriSchemeHttps,
            _ => throw new ArgumentException($"Unsupported URI scheme '{uri.Scheme}'. Expected http, https, ws, or wss.", nameof(uri))
        };

        var builder = new UriBuilder(uri)
        {
            Scheme = scheme,
            Path = uri.AbsolutePath.TrimEnd('/'),
            Query = string.Empty,
            Fragment = string.Empty
        };

        if (uri.IsDefaultPort)
        {
            builder.Port = -1;
        }

        return builder.Uri;
    }

    /// <summary>Snaps an image size to the nearest supported Music Assistant imageproxy size.</summary>
    public static int NormalizeImageSize(int size)
    {
        if (size <= 0)
            return 0;

        foreach (var candidate in SupportedImageSizes)
        {
            if (candidate > 0 && size <= candidate)
                return candidate;
        }

        return SupportedImageSizes[^1];
    }

    private static string NormalizeProxySizeQuery(string url)
    {
        var queryIdx = url.IndexOf('?');
        if (queryIdx < 0 || !url.AsSpan(0, queryIdx).Contains("/imageproxy", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        var fragmentIdx = url.IndexOf('#', queryIdx);
        var queryEnd = fragmentIdx >= 0 ? fragmentIdx : url.Length;
        var querySpan = url.AsSpan(queryIdx + 1, queryEnd - queryIdx - 1);

        // Scan parameters in-place without allocating unless a size value actually changes.
        var pos = 0;
        while (pos < querySpan.Length)
        {
            var ampIdx = querySpan[pos..].IndexOf('&');
            var segLen = ampIdx >= 0 ? ampIdx : querySpan.Length - pos;
            var seg = querySpan.Slice(pos, segLen);

            if (seg.StartsWith("size=", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(seg[5..], out var parsed))
            {
                var normalized = NormalizeImageSize(parsed);
                if (normalized != parsed)
                {
                    var absStart = queryIdx + 1 + pos + 5;
                    var absEnd = queryIdx + 1 + pos + segLen;
                    return string.Concat(url.AsSpan(0, absStart), normalized.ToString(System.Globalization.CultureInfo.InvariantCulture), url.AsSpan(absEnd));
                }
            }

            if (ampIdx < 0)
                break;

            pos += ampIdx + 1;
        }

        return url;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        MusicAssistantClientWs? ws;
        MusicAssistantClientRpc? rpc;
        lock (_connectionLock)
        {
            ws = _wsConnection;
            rpc = _rpcConnection;
            _wsConnection = null;
            _rpcConnection = null;
        }

        ws?.Dispose();
        rpc?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        MusicAssistantClientWs? ws;
        MusicAssistantClientRpc? rpc;
        lock (_connectionLock)
        {
            ws = _wsConnection;
            rpc = _rpcConnection;
            _wsConnection = null;
            _rpcConnection = null;
        }

        if (ws is not null)
        {
            await ws.DisposeAsync().ConfigureAwait(false);
        }
        rpc?.Dispose();
        GC.SuppressFinalize(this);
    }
}
