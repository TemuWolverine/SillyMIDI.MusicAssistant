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
    /// <summary>Get OAuth authorization URL for authentication. For OAuth providers (like Home Assistant), this returns the URL that the user should visit in their browser to authorize the application.</summary>
    [ToRpc]
    public static async Task<DictstringResponse> AuthAuthorizationUrlAsync(this MusicAssistantClientWs c, string providerId, string? returnUrl = null, string? codeChallenge = null, string? codeChallengeMethod = null, string? redirectTarget = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthAuthorizationUrl);
        m.AddRequired("provider_id", providerId);
        m.Add("return_url", returnUrl);
        m.Add("code_challenge", codeChallenge);
        m.Add("code_challenge_method", codeChallengeMethod);
        m.Add("redirect_target", redirectTarget);
        return await SendAsync<DictstringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Complete a sign-in that returned to the remote app, for an access token.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> AuthExchangeAsync(this MusicAssistantClientWs c, string state, string code, string codeVerifier, string? deviceName = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthExchange);
        m.AddRequired("state", state);
        m.AddRequired("code", code);
        m.AddRequired("code_verifier", codeVerifier);
        m.Add("device_name", deviceName);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Exchange a join code for an access token (public API). This is the public API endpoint for short-code authentication. Clients call this with a code (e.g., from QR scan or link) to receive a JWT token.</summary>
    [ToRpc]
    public static async Task<AuthResponse> AuthJoinCodeExchangeAsync(this MusicAssistantClientWs c, string code, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthJoinCodeExchange);
        m.AddRequired("code", code);
        return await SendAsync<AuthResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Revoke a specific join code (admin only).</summary>
    [ToRpc]
    public static async Task AuthJoinCodeRevokeAsync(this MusicAssistantClientWs c, string codeId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthJoinCodeRevoke);
        m.AddRequired("code_id", codeId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>List join codes, optionally filtered by user (admin only).</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> AuthJoinCodesAsync(this MusicAssistantClientWs c, string? userId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthJoinCodes);
        m.Add("user_id", userId);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Authenticate user with credentials via WebSocket. This command allows clients to authenticate over the WebSocket connection using username/password or other provider-specific credentials.</summary>
    [ToRpc]
    public static async Task<AuthResponse> AuthLoginAsync(this MusicAssistantClientWs c, JsonElement extraCredentials, string? username = null, string? password = null, string? providerId = null, string? deviceName = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthLogin);
        m.Add("extra_credentials", extraCredentials);
        m.Add("username", username);
        m.Add("password", password);
        m.Add("provider_id", providerId);
        m.Add("device_name", deviceName);
        return await SendAsync<AuthResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Logout current user by revoking the current token.</summary>
    [ToRpc]
    public static async Task AuthLogoutAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthLogout);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get current authenticated user information.</summary>
    [ToRpc]
    public static async Task<UserResponse> AuthMeAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthMe);
        return await SendAsync<UserResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get list of available authentication providers. Returns information about all available login providers including whether they require OAuth redirect flow and whether a sign-in can return to the remote app.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> AuthProvidersAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthProviders);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a custom user role (requires the users.manage scope). A custom role always browses, plays and controls players and queues, holds the scopes a granted scope is of no use without as well, and is never granted the scopes that stay with the admin role.</summary>
    [ToRpc]
    public static async Task<RoleResponse> AuthRoleCreateAsync(this MusicAssistantClientWs c, string name, List<Scope> scopes, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthRoleCreate);
        m.AddRequired("name", name);
        m.Add("scopes", scopes, MusicAssistantJsonContext.Default.ListScope);
        return await SendAsync<RoleResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete a custom user role (requires the users.manage scope).</summary>
    [ToRpc]
    public static async Task AuthRoleDeleteAsync(this MusicAssistantClientWs c, string roleId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthRoleDelete);
        m.AddRequired("role_id", roleId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update a custom user role (requires the users.manage scope). When its scopes change, the live sessions of the users holding the role are closed, so their clients reconnect with the new scopes.</summary>
    [ToRpc]
    public static async Task<RoleResponse> AuthRoleUpdateAsync(this MusicAssistantClientWs c, string roleId, string? name = null, List<Scope>? scopes = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthRoleUpdate);
        m.AddRequired("role_id", roleId);
        m.Add("name", name);
        m.Add("scopes", scopes, MusicAssistantJsonContext.Default.ListScope);
        return await SendAsync<RoleResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get all user roles: the builtin roles first, then the custom roles by name.</summary>
    [ToRpc]
    public static async Task<RoleListResponse> AuthRolesAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthRoles);
        return await SendAsync<RoleListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get the scopes granted by each of the builtin and custom user roles, by role id.</summary>
    [ToRpc]
    public static async Task<DictstringListResponse> AuthScopesAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthScopes);
        return await SendAsync<DictstringListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a new long-lived access token for current user or another user (admin only). Long-lived tokens are intended for external integrations and API access. They expire after 1 year and do NOT auto-renew on use. Short-lived tokens (for regular user sessions) are only created during login and auto-renew on each use (sliding 30-day expiration window). Long-lived tokens cannot be created for guest accounts.</summary>
    [ToRpc]
    public static async Task<StringResponse> AuthTokenCreateAsync(this MusicAssistantClientWs c, string name, string? userId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthTokenCreate);
        m.AddRequired("name", name);
        m.Add("user_id", userId);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Revoke an auth token.</summary>
    [ToRpc]
    public static async Task AuthTokenRevokeAsync(this MusicAssistantClientWs c, string tokenId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthTokenRevoke);
        m.AddRequired("token_id", tokenId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get current user's auth tokens or another user's tokens (admin only). The last_used_at timestamp is persisted at most once per hour, so it may lag actual token usage by up to an hour.</summary>
    [ToRpc]
    public static async Task<AuthTokenResponse> AuthTokensAsync(this MusicAssistantClientWs c, string? userId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthTokens);
        m.Add("user_id", userId);
        return await SendAsync<AuthTokenResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get user by ID (requires the users.read scope).</summary>
    [ToRpc]
    public static async Task<UserResponse> AuthUserAsync(this MusicAssistantClientWs c, string userId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUser);
        m.AddRequired("user_id", userId);
        return await SendAsync<UserResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Create a new user with built-in authentication (admin only).</summary>
    [ToRpc]
    public static async Task<UserResponse> AuthUserCreateAsync(this MusicAssistantClientWs c, string username, string password, string? role = null, string? displayName = null, string? avatarUrl = null, List<string>? playerFilter = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserCreate);
        m.AddRequired("username", username);
        m.AddRequired("password", password);
        m.Add("role", role);
        m.Add("display_name", displayName);
        m.Add("avatar_url", avatarUrl);
        m.Add("player_filter", playerFilter, MusicAssistantJsonContext.Default.ListString);
        return await SendAsync<UserResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Delete user account (admin only). The Home Assistant system user can not be deleted.</summary>
    [ToRpc]
    public static async Task AuthUserDeleteAsync(this MusicAssistantClientWs c, string userId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserDelete);
        m.AddRequired("user_id", userId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Disable user account (admin only). The Home Assistant system user can not be disabled.</summary>
    [ToRpc]
    public static async Task AuthUserDisableAsync(this MusicAssistantClientWs c, string userId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserDisable);
        m.AddRequired("user_id", userId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Enable user account (admin only).</summary>
    [ToRpc]
    public static async Task AuthUserEnableAsync(this MusicAssistantClientWs c, string userId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserEnable);
        m.AddRequired("user_id", userId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get current user's linked authentication providers.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> AuthUserProvidersAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserProviders);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Unlink authentication provider from user (admin only).</summary>
    [ToRpc]
    public static async Task<BooleanResponse> AuthUserUnlinkProviderAsync(this MusicAssistantClientWs c, string userId, string providerType, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserUnlinkProvider);
        m.AddRequired("user_id", userId);
        m.AddRequired("provider_type", providerType);
        return await SendAsync<BooleanResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update user profile information. Users can update their own profile. Admins can update any user including role and password. The username, role and password of the Home Assistant system user can not be changed. A guest can not change its own username or password.</summary>
    [ToRpc]
    public static async Task<UserResponse> AuthUserUpdateAsync(this MusicAssistantClientWs c, string? userId = null, string? username = null, string? displayName = null, string? avatarUrl = null, string? password = null, string? role = null, Dictionary<string, JsonElement>? preferences = null, List<string>? playerFilter = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUserUpdate);
        m.Add("user_id", userId);
        m.Add("username", username);
        m.Add("display_name", displayName);
        m.Add("avatar_url", avatarUrl);
        m.Add("password", password);
        m.Add("role", role);
        m.Add("preferences", preferences, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        m.Add("player_filter", playerFilter, MusicAssistantJsonContext.Default.ListString);
        return await SendAsync<UserResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get all users (requires the users.read scope). The Home Assistant system user is listed as well, with the service role.</summary>
    [ToRpc]
    public static async Task<UserListResponse> AuthUsersAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.AuthUsers);
        return await SendAsync<UserListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
