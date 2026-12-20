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
    /// <summary>Cancel a pending or running task.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksCancelAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksCancel);
        m.AddRequired("task_id", taskId);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove finished non-scheduled tasks from history.</summary>
    [ToRpc]
    public static async Task TasksClearFinishedAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksClearFinished);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return a single task by id.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksGetAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksGet);
        m.AddRequired("task_id", taskId);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return all visible managed tasks.</summary>
    [ToRpc]
    public static async Task<BackgroundTasksResponse> TasksListAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksList);
        return await SendAsync<BackgroundTasksResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Return the log buffer for a single task.</summary>
    [ToRpc]
    public static async Task<StringResponse> TasksLogAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksLog);
        m.AddRequired("task_id", taskId);
        return await SendAsync<StringResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Remove a finished task from history.</summary>
    [ToRpc]
    public static async Task TasksRemoveAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRemove);
        m.AddRequired("task_id", taskId);
        await SendCommandAsync(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Retry a failed or cancelled task, ahead of other pending tasks.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksRetryAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRetry);
        m.AddRequired("task_id", taskId);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Queue a task to run next, ahead of other pending tasks.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksRunAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRun);
        m.AddRequired("task_id", taskId);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Enable or disable automatic scheduling for a recurring task.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksSetEnabledAsync(this MusicAssistantClientWs c, string taskId, bool enabled, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksSetEnabled);
        m.AddRequired("task_id", taskId);
        m.Add("enabled", enabled);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Update the schedule definition for a recurring task.</summary>
    [ToRpc]
    public static async Task<BackgroundTaskResponse> TasksUpdateScheduleAsync(this MusicAssistantClientWs c, string taskId, TaskSchedule schedule, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksUpdateSchedule);
        m.AddRequired("task_id", taskId);
        m.Add("schedule", schedule, MusicAssistantJsonContext.Default.TaskSchedule);
        return await SendAsync<BackgroundTaskResponse>(c, m, cancellationToken).ConfigureAwait(false);
    }

}
