using SillyMIDI.MusicAssistant.Models;

namespace SillyMIDI.MusicAssistant.Helpers;

/// <summary>
/// Unified player control action matching the Music Assistant MCP <c>control_player</c> tool.
/// </summary>
public enum PlayerControlCommand
{
    Play,
    Pause,
    PlayPause,
    Stop,
    Next,
    Previous,
    PowerOn,
    PowerOff,
    ClearQueue,
    Seek
}

/// <summary>
/// Snapshot of a player's active queue state and upcoming items.
/// </summary>
/// <param name="Queue">The active <see cref="PlayerQueue"/>.</param>
/// <param name="UpcomingItems">The upcoming <see cref="QueuedItem"/> entries.</param>
public sealed record QueueSnapshot(
    PlayerQueue Queue,
    IReadOnlyList<QueuedItem> UpcomingItems);

/// <summary>
/// Aggregated favorites returned across Music Assistant media types.
/// </summary>
public sealed record FavoritesResult
{
    public IReadOnlyList<Item> Tracks { get; init; } = [];
    public IReadOnlyList<Album> Albums { get; init; } = [];
    public IReadOnlyList<Artist> Artists { get; init; } = [];
    public IReadOnlyList<Playlist> Playlists { get; init; } = [];
    public IReadOnlyList<Radio> Radios { get; init; } = [];
    public IReadOnlyList<Podcast> Podcasts { get; init; } = [];
    public IReadOnlyList<Audiobook> Audiobooks { get; init; } = [];
}
