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
    /// <summary>Get play counts grouped by decade for library tracks with known album years. Tracks linked to multiple albums use their earliest known album year; provider-only plays without a library mapping are omitted.</summary>
    [ToRpc]
    public static async Task<DistributionItemListResponse> StatisticsDecadeDistributionAsync(this MusicAssistantClientWs c, string? period = null, int? limit = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsDecadeDistribution);
        m.Add("period", period);
        m.Add("limit", limit);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<DistributionItemListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get genre distribution (play counts by genre). Counts plays for tracks with known library genre mappings.</summary>
    [ToRpc]
    public static async Task<DistributionItemListResponse> StatisticsGenreDistributionAsync(this MusicAssistantClientWs c, string? period = null, int? limit = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsGenreDistribution);
        m.Add("period", period);
        m.Add("limit", limit);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<DistributionItemListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get listening activity heatmap (plays by hour of day and weekday).</summary>
    [ToRpc]
    public static async Task<HeatmapPointListResponse> StatisticsListeningActivityAsync(this MusicAssistantClientWs c, string? period = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsListeningActivity);
        m.Add("period", period);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<HeatmapPointListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sum stored durations for completed plays resolvable to library tracks. Plays without a library mapping or known duration are omitted. Genre grouping also requires library genre mappings. Artist results carry the artist in `item`, so same-named artists stay separate; genre results have no `item`.</summary>
    [ToRpc]
    public static async Task<ListeningTimeItemListResponse> StatisticsListeningTimeAsync(this MusicAssistantClientWs c, string? period = null, string? groupBy = null, int? limit = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsListeningTime);
        m.Add("period", period);
        m.Add("group_by", groupBy);
        m.Add("limit", limit);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<ListeningTimeItemListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get play count for an item, using track plays for albums and credits for artists.</summary>
    [ToRpc]
    public static async Task<CountResponse> StatisticsPlayCountAsync(this MusicAssistantClientWs c, string itemId, string provider, MediaType mediaType, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsPlayCount);
        m.AddRequired("item_id", itemId);
        m.AddRequired("provider", provider);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<CountResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get paginated play history with optional time range filtering. Shows complete user history without provider availability filtering.</summary>
    [ToRpc]
    public static async Task<ItemMappingListResponse> StatisticsPlayHistoryAsync(this MusicAssistantClientWs c, int? limit = null, List<MediaType>? mediaTypes = null, int? playedAfterTimestamp = null, int? offset = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsPlayHistory);
        m.Add("limit", limit);
        m.Add("media_types", mediaTypes, MusicAssistantJsonContext.Default.ListMediaType);
        m.Add("played_after_timestamp", playedAfterTimestamp);
        m.Add("offset", offset);
        return await SendAsync<ItemMappingListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get play counts over time (time series data). The series is complete: every bucket from the start of the period (or the first play, for 'all_time') through the current bucket is returned oldest first, with a value of 0 for buckets without plays. When the period holds no plays at all, an empty list is returned.</summary>
    [ToRpc]
    public static async Task<TimeSeriesPointListResponse> StatisticsPlaysOverTimeAsync(this MusicAssistantClientWs c, string? period = null, string? granularity = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsPlaysOverTime);
        m.Add("period", period);
        m.Add("granularity", granularity);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<TimeSeriesPointListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Get most played items in a time period.</summary>
    [ToRpc]
    public static async Task<TopItemResultListResponse> StatisticsTopItemsAsync(this MusicAssistantClientWs c, MediaType mediaType, string? period = null, int? limit = null, string? timezone = null, List<string>? users = null, bool? allUsers = null, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.StatisticsTopItems);
        m.Add("media_type", mediaType, MusicAssistantJsonContext.Default.MediaType);
        m.Add("period", period);
        m.Add("limit", limit);
        m.Add("timezone", timezone);
        m.Add("users", users, MusicAssistantJsonContext.Default.ListString);
        m.Add("all_users", allUsers);
        return await SendAsync<TopItemResultListResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
