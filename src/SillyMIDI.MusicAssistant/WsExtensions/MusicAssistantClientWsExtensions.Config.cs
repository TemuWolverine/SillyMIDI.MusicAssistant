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
    /// <summary>Return all core controllers config options.</summary>
    [ToRpc]
    public static async Task<CoreConfigListResponse> ConfigCoreAsync(this MusicAssistantClientWs c, bool? includeValues = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCore);
        m.Add("include_values", includeValues);
        return await SendAsync<CoreConfigListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return configuration for a single core controller, with dynamic options populated.</summary>
    [ToRpc]
    public static async Task<CoreConfigResponse> ConfigCoreGetAsync(this MusicAssistantClientWs c, string domain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCoreGet);
        m.AddRequired("domain", domain);
        return await SendAsync<CoreConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return Config entries to configure a core controller.</summary>
    [ToRpc]
    public static async Task<ConfigEntryListResponse> ConfigCoreGetEntriesAsync(this MusicAssistantClientWs c, string domain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCoreGetEntries);
        m.AddRequired("domain", domain);
        return await SendAsync<ConfigEntryListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return single configentry value for a core controller.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigCoreGetValueAsync(this MusicAssistantClientWs c, string domain, string key, JsonElement? @default = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCoreGetValue);
        m.AddRequired("domain", domain);
        m.AddRequired("key", key);
        m.Add("default", @default);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Run a one-shot action button from a core module's config. A ``ConfigActionResult`` holds the outcome to report to the user; an empty list means the action ran with nothing to report; a non-empty list holds the entries the config form should re-render with.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigCoreInvokeActionAsync(this MusicAssistantClientWs c, string domain, string action, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCoreInvokeAction);
        m.AddRequired("domain", domain);
        m.AddRequired("action", action);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save CoreController Config values.</summary>
    [ToRpc]
    public static async Task<CoreConfigResponse> ConfigCoreSaveAsync(this MusicAssistantClientWs c, string domain, Dictionary<string, JsonElement> values, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigCoreSave);
        m.AddRequired("domain", domain);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<CoreConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the metadata for all stored convolution impulse responses.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigDspIrsListAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspIrsList);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a stored convolution impulse response by its identifier.</summary>
    [ToRpc]
    public static async Task ConfigDspIrsRemoveAsync(this MusicAssistantClientWs c, string irId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspIrsRemove);
        m.AddRequired("ir_id", irId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Store a convolution impulse response and return its metadata record.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigDspIrsUploadAsync(this MusicAssistantClientWs c, string name, string data, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspIrsUpload);
        m.AddRequired("name", name);
        m.AddRequired("data", data);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all user-defined DSP presets.</summary>
    [ToRpc]
    public static async Task<DSPConfigPresetListResponse> ConfigDspPresetsGetAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspPresetsGet);
        return await SendAsync<DSPConfigPresetListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a user-defined DSP preset.</summary>
    [ToRpc]
    public static async Task ConfigDspPresetsRemoveAsync(this MusicAssistantClientWs c, string presetId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspPresetsRemove);
        m.AddRequired("preset_id", presetId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save/update a user-defined DSP presets. This method will validate the config before saving it to the persistent storage.</summary>
    [ToRpc]
    public static async Task<DSPConfigPresetResponse> ConfigDspPresetsSaveAsync(this MusicAssistantClientWs c, DSPConfigPreset preset, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigDspPresetsSave);
        m.Add("preset", preset, MusicAssistantJsonContext.Default.DSPConfigPreset);
        return await SendAsync<DSPConfigPresetResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Abort a running flow (user cancelled).</summary>
    [ToRpc]
    public static async Task ConfigFlowsAbortAsync(this MusicAssistantClientWs c, string flowId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigFlowsAbort);
        m.AddRequired("flow_id", flowId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the current step of a running flow (idempotent re-render, never advances).</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigFlowsGetAsync(this MusicAssistantClientWs c, string flowId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigFlowsGet);
        m.AddRequired("flow_id", flowId);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Submit the user's values for the flow's pending FORM step. Returns the flow's next step, or the same FORM step (with per-field errors set) when validation failed.</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigFlowsSubmitAsync(this MusicAssistantClientWs c, string flowId, Dictionary<string, JsonElement> values, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigFlowsSubmit);
        m.AddRequired("flow_id", flowId);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all (stored) queue configurations.</summary>
    [ToRpc]
    public static async Task<PlayerQueueConfigListResponse> ConfigPlayerQueuesAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayerQueues);
        return await SendAsync<PlayerQueueConfigListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) configuration for a single queue, with dynamic options populated.</summary>
    [ToRpc]
    public static async Task<PlayerQueueConfigResponse> ConfigPlayerQueuesGetAsync(this MusicAssistantClientWs c, string queueId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayerQueuesGet);
        m.AddRequired("queue_id", queueId);
        return await SendAsync<PlayerQueueConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all Config Entries to configure a queue.</summary>
    [ToRpc]
    public static async Task<ConfigEntryListResponse> ConfigPlayerQueuesGetEntriesAsync(this MusicAssistantClientWs c, string queueId, string? action = null, Dictionary<string, JsonElement>? values = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayerQueuesGetEntries);
        m.AddRequired("queue_id", queueId);
        m.Add("action", action);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<ConfigEntryListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return single config(entry) value for a queue.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigPlayerQueuesGetValueAsync(this MusicAssistantClientWs c, string queueId, string key, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayerQueuesGetValue);
        m.AddRequired("queue_id", queueId);
        m.AddRequired("key", key);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save/update PlayerQueueConfig.</summary>
    [ToRpc]
    public static async Task<PlayerQueueConfigResponse> ConfigPlayerQueuesSaveAsync(this MusicAssistantClientWs c, string queueId, Dictionary<string, JsonElement> values, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayerQueuesSave);
        m.AddRequired("queue_id", queueId);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<PlayerQueueConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all known player configurations, optionally filtered by provider id.</summary>
    [ToRpc]
    public static async Task<PlayerConfigListResponse> ConfigPlayersAsync(this MusicAssistantClientWs c, string? provider = null, bool? includeValues = null, bool? includeUnavailable = null, bool? includeDisabled = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayers);
        m.Add("provider", provider);
        m.Add("include_values", includeValues);
        m.Add("include_unavailable", includeUnavailable);
        m.Add("include_disabled", includeDisabled);
        return await SendAsync<PlayerConfigListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Apply a persisted DSP preset to a player.</summary>
    [ToRpc]
    public static async Task<DSPConfigResponse> ConfigPlayersDspApplyPresetAsync(this MusicAssistantClientWs c, string playerId, string presetId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersDspApplyPreset);
        m.AddRequired("player_id", playerId);
        m.AddRequired("preset_id", presetId);
        return await SendAsync<DSPConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the DSP Configuration for a player. In case the player does not have a DSP configuration, a default one is returned.</summary>
    [ToRpc]
    public static async Task<DSPConfigResponse> ConfigPlayersDspGetAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersDspGet);
        m.AddRequired("player_id", playerId);
        return await SendAsync<DSPConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save/update DSPConfig for a player. This method will validate the config and apply it to the player.</summary>
    [ToRpc]
    public static async Task<DSPConfigResponse> ConfigPlayersDspSaveAsync(this MusicAssistantClientWs c, string playerId, DSPConfig config, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersDspSave);
        m.AddRequired("player_id", playerId);
        m.Add("config", config, MusicAssistantJsonContext.Default.DSPConfig);
        return await SendAsync<DSPConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return (full) configuration for a single player.</summary>
    [ToRpc]
    public static async Task<PlayerConfigResponse> ConfigPlayersGetAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersGet);
        m.AddRequired("player_id", playerId);
        return await SendAsync<PlayerConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return Config entries to configure a player.</summary>
    [ToRpc]
    public static async Task<ConfigEntryListResponse> ConfigPlayersGetEntriesAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersGetEntries);
        m.AddRequired("player_id", playerId);
        return await SendAsync<ConfigEntryListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return single configentry value for a player.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigPlayersGetValueAsync(this MusicAssistantClientWs c, string playerId, string key, bool? unpackSplittedValues = null, JsonElement? @default = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersGetValue);
        m.AddRequired("player_id", playerId);
        m.AddRequired("key", key);
        m.Add("unpack_splitted_values", unpackSplittedValues);
        m.Add("default", @default);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Run a one-shot action button from a player's config. A protocol-prefixed action (``&lt;protocol_id&gt;||protocol||&lt;action&gt;``) is routed to that protocol of the player, any other to its own protocol; the player's entries are then re-rendered so the injected protocol entries pick up any state change. A ``ConfigActionResult`` holds the outcome to report to the user; an empty list means the action ran with nothing to report; a non-empty list holds the player's entries the config form should re-render with.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigPlayersInvokeActionAsync(this MusicAssistantClientWs c, string playerId, string action, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersInvokeAction);
        m.AddRequired("player_id", playerId);
        m.AddRequired("action", action);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove PlayerConfig.</summary>
    [ToRpc]
    public static async Task ConfigPlayersRemoveAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersRemove);
        m.AddRequired("player_id", playerId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save/update PlayerConfig.</summary>
    [ToRpc]
    public static async Task<PlayerConfigResponse> ConfigPlayersSaveAsync(this MusicAssistantClientWs c, string playerId, Dictionary<string, JsonElement> values, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersSave);
        m.AddRequired("player_id", playerId);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        return await SendAsync<PlayerConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start the setup flow for a player (e.g. pairing). The flow is that of one of the protocols of the player and persists to that protocol's own config. The player's own protocol comes first when it has a flow; else the single audio protocol that needs setup runs directly, or - when more than one does - a form lets the user pick which protocol to set up. Also serves on-demand re-runs: when nothing needs setup (anymore), the choice falls back to any protocol that merely has a flow, so a step the user skipped earlier - an optional pairing, say - remains reachable.</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigPlayersSetupAsync(this MusicAssistantClientWs c, string playerId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigPlayersSetup);
        m.AddRequired("player_id", playerId);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all known provider configurations, optionally filtered by ProviderType. A caller that does not manage every music source is served only the music sources it may use.</summary>
    [ToRpc]
    public static async Task<ProviderConfigListResponse> ConfigProvidersAsync(this MusicAssistantClientWs c, ProviderType? providerType = null, string? providerDomain = null, bool? includeValues = null, bool? includeUnavailable = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProviders);
        m.AddValue("provider_type", providerType, MusicAssistantJsonContext.Default.ProviderType);
        m.Add("provider_domain", providerDomain);
        m.Add("include_values", includeValues);
        m.Add("include_unavailable", includeUnavailable);
        return await SendAsync<ProviderConfigListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return configuration for a single provider.</summary>
    [ToRpc]
    public static async Task<ProviderConfigResponse> ConfigProvidersGetAsync(this MusicAssistantClientWs c, string instanceId, bool? includeUnavailable = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersGet);
        m.AddRequired("instance_id", instanceId);
        m.Add("include_unavailable", includeUnavailable);
        return await SendAsync<ProviderConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the config (options) entries for an existing provider instance. Options are resolved from the loaded provider instance (from its current config and capabilities). When the instance is not loaded, only the server-injected default entries are returned - the frontend surfaces the load error and a Reconfigure action for a failed provider instead of an editable options form.</summary>
    [ToRpc]
    public static async Task<ConfigEntryListResponse> ConfigProvidersGetEntriesAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersGetEntries);
        m.AddRequired("instance_id", instanceId);
        return await SendAsync<ConfigEntryListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return single configentry value for a provider.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigProvidersGetValueAsync(this MusicAssistantClientWs c, string instanceId, string key, JsonElement? @default = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersGetValue);
        m.AddRequired("instance_id", instanceId);
        m.AddRequired("key", key);
        m.Add("default", @default);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Run a one-shot action button from a provider's options. A ``ConfigActionResult`` holds the outcome to report to the user; an empty list means the action ran with nothing to report; a non-empty list holds the entries the options page should re-render with. A caller that does not manage every music source may only do this on a music source it owns.</summary>
    [ToRpc]
    public static async Task<JsonElementResponse> ConfigProvidersInvokeActionAsync(this MusicAssistantClientWs c, string instanceId, string action, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersInvokeAction);
        m.AddRequired("instance_id", instanceId);
        m.AddRequired("action", action);
        return await SendAsync<JsonElementResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start the reconfigure flow on an existing provider instance (covers reauth). A caller that does not manage every music source may only reconfigure a music source it owns, of a provider that members may set up themselves.</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigProvidersReconfigureAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersReconfigure);
        m.AddRequired("instance_id", instanceId);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reload a provider instance. A caller that does not manage every music source may only reload a music source it owns.</summary>
    [ToRpc]
    public static async Task ConfigProvidersReloadAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersReload);
        m.AddRequired("instance_id", instanceId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a provider instance and its config. A caller that does not manage every music source may only remove a music source it owns.</summary>
    [ToRpc]
    public static async Task ConfigProvidersRemoveAsync(this MusicAssistantClientWs c, string instanceId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersRemove);
        m.AddRequired("instance_id", instanceId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Save changes to an existing Provider(instance) config. Adding a new instance goes exclusively through the setup flow (``config/providers/setup``); this endpoint only updates an existing instance. A caller that does not manage every music source may only update a music source it owns.</summary>
    [ToRpc]
    public static async Task<ProviderConfigResponse> ConfigProvidersSaveAsync(this MusicAssistantClientWs c, string providerDomain, Dictionary<string, JsonElement> values, string? instanceId = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersSave);
        m.AddRequired("provider_domain", providerDomain);
        m.Add("values", values, MusicAssistantJsonContext.Default.DictionaryStringJsonElement);
        m.Add("instance_id", instanceId);
        return await SendAsync<ProviderConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Set who owns a music source and who else may use it. An admin may set this for any music source; any other caller may only change the sharing of a source it owns. The owner and the users on the share list keep their place while their account is disabled. A source without an owner must be shared with someone, as nobody could use it otherwise, and an account without an owner can not be kept to its owner.</summary>
    [ToRpc]
    public static async Task<ProviderConfigResponse> ConfigProvidersSetAccessAsync(this MusicAssistantClientWs c, string instanceId, ProviderSharing sharing, string? owner = null, List<string>? sharedUsers = null, SharedPlayback? sharedPlayback = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersSetAccess);
        m.AddRequired("instance_id", instanceId);
        m.Add("sharing", sharing, MusicAssistantJsonContext.Default.ProviderSharing);
        m.Add("owner", owner);
        m.Add("shared_users", sharedUsers, MusicAssistantJsonContext.Default.ListString);
        m.AddValue("shared_playback", sharedPlayback, MusicAssistantJsonContext.Default.SharedPlayback);
        return await SendAsync<ProviderConfigResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start the setup flow to add a new instance of the given provider. For a provider without a setup flow (no user input needed) the instance is created right away and a FINISH step is returned, so the add-provider path is uniform for all providers. A caller that does not manage every music source may only add a music service that allows more than one account; the new instance is then its own.</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigProvidersSetupAsync(this MusicAssistantClientWs c, string providerDomain, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersSetup);
        m.AddRequired("provider_domain", providerDomain);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the users a music source or playlist can be shared with. Every enabled member and the Home Assistant system user are listed, without their role or settings. Guests are left out unless requested.</summary>
    [ToRpc]
    public static async Task<UserSummaryListResponse> ConfigProvidersShareCandidatesAsync(this MusicAssistantClientWs c, bool? includeGuests = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigProvidersShareCandidates);
        m.Add("include_guests", includeGuests);
        return await SendAsync<UserSummaryListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Start the troubleshooter, which helps the user with a problem. Without a target or area it first asks what the problem is about: a player, a provider the caller may manage, or something else. It then asks what the user notices and offers what helps, which with an AI engine set up includes asking that engine about the problem in the user's own words. The flow finishes on one of these steps:</summary>
    [ToRpc]
    public static async Task<SetupFlowStepResponse> ConfigTroubleshootAsync(this MusicAssistantClientWs c, string? playerId = null, string? instanceId = null, string? area = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.ConfigTroubleshoot);
        m.Add("player_id", playerId);
        m.Add("instance_id", instanceId);
        m.Add("area", area);
        return await SendAsync<SetupFlowStepResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
