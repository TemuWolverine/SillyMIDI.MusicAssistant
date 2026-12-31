using System.Buffers;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using SillyMIDI.MusicAssistant.Messages;
using SillyMIDI.MusicAssistant.Models;
using SillyMIDI.MusicAssistant.Models.Auth;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// HTTP RPC and REST transport client for the Music Assistant server API.
/// </summary>
public class MusicAssistantClientRpc : IMusicAssistantClientRpc
{
    private const int MaxIncomingResponseBytes = 32 * 1024 * 1024;
    private const int ReadChunkSize = 16 * 1024;
    private static readonly MediaTypeHeaderValue JsonMediaType = new("application/json") { CharSet = "utf-8" };

    internal readonly MusicAssistantClient Parent;
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private sealed record CachedAuthHeader(string Token, AuthenticationHeaderValue Header);

    private readonly MusicAssistantClientOptions _options;
    private string _baseUrl;
    private string? _token;
    private CachedAuthHeader? _cachedAuth;
    private int _disposed;

    public MusicAssistantClientRpc(MusicAssistantClient parentClient, string baseUrl, MusicAssistantClientOptions? options = null)
    {
        Parent = parentClient;
        _baseUrl = baseUrl;
        _options = options ?? parentClient.Options;
        if (_options.HttpClient is not null)
        {
            _httpClient = _options.HttpClient;
            _ownsHttpClient = false;
        }
        else
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
            };
            _httpClient = new HttpClient(handler, disposeHandler: true);
            _ownsHttpClient = true;
        }
    }

    internal void SetToken(string token) => _token = token;

    internal void SetUrl(string url) => _baseUrl = url;

    /// <inheritdoc />
    public Task<T?> SendAsync<T>(MessageBase message, CancellationToken cancellationToken = default)
        => SendAsync(message, JsonTypeInfoCache<T>.TypeInfo, cancellationToken);

    /// <inheritdoc />
    public async Task<T?> SendAsync<T>(MessageBase message, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(message);
        EnsureBaseUrlConfigured();

        using var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl)
        {
            Content = CreateJsonContent(message.ToUtf8Bytes())
        };
        ApplyAuthorizationHeader(request);

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, message.Command);
        }

        return await DeserializeResponseAsync(response, typeInfo, effectiveToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task SendAsync(MessageBase message, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(message);
        EnsureBaseUrlConfigured();

        using var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl)
        {
            Content = CreateJsonContent(message.ToUtf8Bytes())
        };
        ApplyAuthorizationHeader(request);

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, message.Command);
        }

        // Drain body so HTTP/1.1 keep-alive connections are returned to the pool.
        await response.Content.CopyToAsync(Stream.Null, effectiveToken).ConfigureAwait(false);
    }

    /// <summary>Calls the REST <c>GET /info</c> endpoint.</summary>
    public async Task<ServerInfo?> GetServerInfoRestAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        var url = Parent.GetRestUrl("info");
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        ApplyAuthorizationHeader(request);

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, "GET /info");
        }

        return await DeserializeResponseAsync(response, MusicAssistantJsonContext.Default.ServerInfo, effectiveToken).ConfigureAwait(false);
    }

    /// <summary>Calls the REST <c>GET /auth/providers</c> endpoint.</summary>
    public async Task<JsonElement> GetAuthProvidersRestAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        var url = Parent.GetRestUrl("auth/providers");
        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, "GET /auth/providers");
        }

        return await DeserializeResponseAsync(response, MusicAssistantJsonContext.Default.JsonElement, effectiveToken).ConfigureAwait(false);
    }

    /// <summary>Calls the REST <c>POST /auth/login</c> endpoint to authenticate with username and password.</summary>
    public async Task<RestAuthResponse?> LoginRestAsync(
        string username,
        string password,
        string providerId = "builtin",
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(password);

        var url = Parent.GetRestUrl("auth/login");
        var payload = new RestLoginRequest
        {
            ProviderId = providerId,
            Credentials = new Dictionary<string, string>(2, StringComparer.Ordinal)
            {
                ["username"] = username,
                ["password"] = password
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = CreateJsonContent(JsonSerializer.SerializeToUtf8Bytes(payload, MusicAssistantJsonContext.Default.RestLoginRequest))
        };

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, "POST /auth/login");
        }

        return await DeserializeResponseAsync(response, MusicAssistantJsonContext.Default.RestAuthResponse, effectiveToken).ConfigureAwait(false);
    }

    /// <summary>Calls the REST <c>POST /setup</c> endpoint for initial server onboarding (when no users exist).</summary>
    public async Task<RestAuthResponse?> SetupRestAsync(
        string username,
        string password,
        string? displayName = null,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentNullException.ThrowIfNull(password);

        var url = Parent.GetRestUrl("setup");
        var payload = new RestSetupRequest
        {
            Username = username,
            Password = password,
            DisplayName = displayName
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = CreateJsonContent(JsonSerializer.SerializeToUtf8Bytes(payload, MusicAssistantJsonContext.Default.RestSetupRequest))
        };

        using var timeoutCts = CreateLinkedTimeoutCts(cancellationToken);
        var effectiveToken = timeoutCts?.Token ?? cancellationToken;
        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, effectiveToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(effectiveToken).ConfigureAwait(false);
            ThrowForErrorResponse(response, errorBody, "POST /setup");
        }

        return await DeserializeResponseAsync(response, MusicAssistantJsonContext.Default.RestAuthResponse, effectiveToken).ConfigureAwait(false);
    }

    private static ByteArrayContent CreateJsonContent(byte[] utf8Bytes)
    {
        var content = new ByteArrayContent(utf8Bytes);
        content.Headers.ContentType = JsonMediaType;
        return content;
    }

    private static async Task<T?> DeserializeResponseAsync<T>(
        HttpResponseMessage response,
        JsonTypeInfo<T> typeInfo,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NoContent ||
            response.Content.Headers.ContentLength == 0)
        {
            return default;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        if (response.Content.Headers.ContentLength is > 0)
        {
            return await JsonSerializer.DeserializeAsync(stream, typeInfo, cancellationToken).ConfigureAwait(false);
        }

        // Unknown Content-Length: read with a bounded buffer so empty 200 OK bodies return default
        // without unbounded MemoryStream growth.
        var writer = new ArrayBufferWriter<byte>(ReadChunkSize);
        var rented = ArrayPool<byte>.Shared.Rent(ReadChunkSize);
        try
        {
            while (true)
            {
                var read = await stream.ReadAsync(rented.AsMemory(0, ReadChunkSize), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    break;
                }

                if (writer.WrittenCount + read > MaxIncomingResponseBytes)
                {
                    throw new InvalidDataException($"HTTP response exceeded maximum allowed size of {MaxIncomingResponseBytes} bytes.");
                }

                writer.Write(rented.AsSpan(0, read));
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }

        return writer.WrittenCount == 0
            ? default
            : JsonSerializer.Deserialize(writer.WrittenSpan, typeInfo);
    }

    private void ApplyAuthorizationHeader(HttpRequestMessage request)
    {
        var token = _token ?? Parent.GetToken();
        if (string.IsNullOrEmpty(token))
            return;

        var cached = Volatile.Read(ref _cachedAuth);
        if (cached is null || !string.Equals(cached.Token, token, StringComparison.Ordinal))
        {
            cached = new CachedAuthHeader(token, new AuthenticationHeaderValue("Bearer", token));
            Volatile.Write(ref _cachedAuth, cached);
        }

        request.Headers.Authorization = cached.Header;
    }

    private void EnsureBaseUrlConfigured()
    {
        if (string.IsNullOrWhiteSpace(_baseUrl))
        {
            _baseUrl = Parent.GetRpcUrl();
        }
    }

    private CancellationTokenSource? CreateLinkedTimeoutCts(CancellationToken cancellationToken)
    {
        var hasTimeout = _options.DefaultRequestTimeout > TimeSpan.Zero && _options.DefaultRequestTimeout != Timeout.InfiniteTimeSpan;
        if (!cancellationToken.CanBeCanceled)
        {
            return hasTimeout ? new CancellationTokenSource(_options.DefaultRequestTimeout) : null;
        }

        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (hasTimeout)
        {
            cts.CancelAfter(_options.DefaultRequestTimeout);
        }
        return cts;
    }

    private static void ThrowForErrorResponse(HttpResponseMessage response, string body, string command)
    {
        string? details = null;
        int? errorCode = null;
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    if (doc.RootElement.TryGetProperty("error_code", out var ec) &&
                        ec.ValueKind == JsonValueKind.Number &&
                        ec.TryGetInt32(out var code))
                        errorCode = code;
                    if (doc.RootElement.TryGetProperty("details", out var d))
                        details = d.GetString() ?? d.GetRawText();
                    else if (doc.RootElement.TryGetProperty("error", out var e))
                        details = e.GetString() ?? e.GetRawText();
                    else if (doc.RootElement.TryGetProperty("message", out var m))
                        details = m.GetString() ?? m.GetRawText();
                }
            }
            catch (JsonException)
            {
                details = body;
            }
        }

        var message = details is not null
            ? $"Music Assistant RPC command '{command}' failed with HTTP {(int)response.StatusCode}: {details}"
            : $"Music Assistant RPC command '{command}' failed with HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).";

        throw new MusicAssistantException(message, command, errorCode, details, response.StatusCode);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
        GC.SuppressFinalize(this);
    }
}
