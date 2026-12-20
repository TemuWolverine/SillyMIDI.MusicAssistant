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
    /// <summary>Return the names of the subfolders of a folder, sorted.</summary>
    [ToRpc]
    public static async Task<StringArrayResponse> StorageFoldersAsync(this MusicAssistantClientWs c, string path, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageFolders);
        m.AddRequired("path", path);
        return await SendAsync<StringArrayResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the storage locations the caller may see and what can be added. Probes the locations whose state is outdated first, which takes at most about 10 seconds.</summary>
    [ToRpc]
    public static async Task<StorageInfoResponse> StorageInfoAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageInfo);
        return await SendAsync<StorageInfoResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Register a folder on this server as a media location. Only possible when the server does not run in a container. A folder that is the mountpoint of a drive or share replaces any location found for that mount, and is not available while nothing is mounted on it.</summary>
    [ToRpc]
    public static async Task<StorageLocationResponse> StorageLocalFoldersAddAsync(this MusicAssistantClientWs c, string path, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageLocalFoldersAdd);
        m.AddRequired("path", path);
        return await SendAsync<StorageLocationResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a registered folder from the media locations. Refused while a music source uses the folder, not while one only reads it as part of its own folder.</summary>
    [ToRpc]
    public static async Task StorageLocalFoldersRemoveAsync(this MusicAssistantClientWs c, string path, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageLocalFoldersRemove);
        m.AddRequired("path", path);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Mount a network share as a media location. Refused when the share is a storage location already, also when it was added in Home Assistant. Nothing is kept when the share does not mount. Under a Supervisor only the Supervisor mounts a share.</summary>
    [ToRpc]
    public static async Task<StorageLocationResponse> StorageNetworkSharesAddAsync(this MusicAssistantClientWs c, ShareType shareType, string server, string share, string? username = null, string? password = null, string? version = null, bool? @readOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageNetworkSharesAdd);
        m.Add("share_type", shareType, MusicAssistantJsonContext.Default.ShareType);
        m.AddRequired("server", server);
        m.AddRequired("share", share);
        m.Add("username", username);
        m.Add("password", password);
        m.Add("version", version);
        m.Add("read_only", @readOnly);
        return await SendAsync<StorageLocationResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Mount a network share again, for example after its server was offline.</summary>
    [ToRpc]
    public static async Task<StorageLocationResponse> StorageNetworkSharesReloadAsync(this MusicAssistantClientWs c, string name, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageNetworkSharesReload);
        m.AddRequired("name", name);
        return await SendAsync<StorageLocationResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Unmount a network share and remove it from the media locations. Refused while a music source uses the share, not while one only reads it as part of its own folder, and when its mount can not be removed. A mount that was changed into another share in Home Assistant is the user's: it stays, and only the share is forgotten here.</summary>
    [ToRpc]
    public static async Task StorageNetworkSharesRemoveAsync(this MusicAssistantClientWs c, string name, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageNetworkSharesRemove);
        m.AddRequired("name", name);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Replace the settings of a network share and mount it with them. The share keeps its previous settings when it does not mount with the new ones.</summary>
    [ToRpc]
    public static async Task<StorageLocationResponse> StorageNetworkSharesUpdateAsync(this MusicAssistantClientWs c, string name, string server, string share, string? username = null, string? password = null, string? version = null, bool? @readOnly = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageNetworkSharesUpdate);
        m.AddRequired("name", name);
        m.AddRequired("server", server);
        m.AddRequired("share", share);
        m.Add("username", username);
        m.Add("password", password);
        m.Add("version", version);
        m.Add("read_only", @readOnly);
        return await SendAsync<StorageLocationResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the folder a Local files music source reads from, and its storage location. The location is not probed, so this answers right away: it is not available once its drive or share is no longer mounted, or once the last probe found it not answering.</summary>
    [ToRpc]
    public static async Task<SourceFolderResponse> StorageSourceFolderAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StorageSourceFolder);
        m.AddRequired("instance_id", instanceId);
        return await SendAsync<SourceFolderResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
