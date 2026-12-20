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
    public static Task<BackgroundTaskResponse> TasksCancelAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksCancel);
        m.AddRequired("task_id", taskId);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

    /// <summary>Remove finished non-scheduled tasks from history.</summary>
    [ToRpc]
    public static Task TasksClearFinishedAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksClearFinished);
        return SendCommandAsync(c, m, cancellationToken);
    }

    /// <summary>Return a single task by id.</summary>
    [ToRpc]
    public static Task<BackgroundTaskResponse> TasksGetAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksGet);
        m.AddRequired("task_id", taskId);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

    /// <summary>Return all visible managed tasks.</summary>
    [ToRpc]
    public static Task<BackgroundTasksResponse> TasksListAsync(this MusicAssistantClientWs c, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksList);
        return SendAsync<BackgroundTasksResponse>(c, m, cancellationToken);
    }

    /// <summary>Return the log buffer for a single task.</summary>
    [ToRpc]
    public static Task<StringResponse> TasksLogAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksLog);
        m.AddRequired("task_id", taskId);
        return SendAsync<StringResponse>(c, m, cancellationToken);
    }

    /// <summary>Remove a finished task from history.</summary>
    [ToRpc]
    public static Task TasksRemoveAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRemove);
        m.AddRequired("task_id", taskId);
        return SendCommandAsync(c, m, cancellationToken);
    }

    /// <summary>Retry a failed or cancelled task, ahead of other pending tasks.</summary>
    [ToRpc]
    public static Task<BackgroundTaskResponse> TasksRetryAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRetry);
        m.AddRequired("task_id", taskId);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

    /// <summary>Queue a task to run next, ahead of other pending tasks.</summary>
    [ToRpc]
    public static Task<BackgroundTaskResponse> TasksRunAsync(this MusicAssistantClientWs c, string taskId, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksRun);
        m.AddRequired("task_id", taskId);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

    /// <summary>Enable or disable automatic scheduling for a recurring task.</summary>
    [ToRpc]
    public static Task<BackgroundTaskResponse> TasksSetEnabledAsync(this MusicAssistantClientWs c, string taskId, bool enabled, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksSetEnabled);
        m.AddRequired("task_id", taskId);
        m.Add("enabled", enabled);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

    /// <summary>Update the schedule definition for a recurring task.</summary>
    [ToRpc]
    public static Task<BackgroundTaskResponse> TasksUpdateScheduleAsync(this MusicAssistantClientWs c, string taskId, TaskSchedule schedule, CancellationToken cancellationToken = default)
    {
        var m = new Message(Commands.TasksUpdateSchedule);
        m.AddRequired("task_id", taskId);
        m.Add("schedule", schedule, MusicAssistantJsonContext.Default.TaskSchedule);
        return SendAsync<BackgroundTaskResponse>(c, m, cancellationToken);
    }

}
