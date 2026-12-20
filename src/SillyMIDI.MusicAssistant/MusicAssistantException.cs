using System.Net;

namespace SillyMIDI.MusicAssistant;

/// <summary>
/// Represents an error returned by the Music Assistant server over WebSocket or HTTP RPC/REST.
/// </summary>
public class MusicAssistantException : Exception
{
    /// <summary>
    /// The command or endpoint path that failed, if known.
    /// </summary>
    public string? Command { get; }

    /// <summary>
    /// The Music Assistant error code returned in the WebSocket error envelope, if present.
    /// </summary>
    public int? ErrorCode { get; }

    /// <summary>
    /// Detailed error message returned by the server, if present.
    /// </summary>
    public string? Details { get; }

    /// <summary>
    /// HTTP status code for RPC/REST failures, if applicable.
    /// </summary>
    public HttpStatusCode? StatusCode { get; }

    public MusicAssistantException(
        string message,
        string? command = null,
        int? errorCode = null,
        string? details = null,
        HttpStatusCode? statusCode = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        Command = command;
        ErrorCode = errorCode;
        Details = details;
        StatusCode = statusCode;
    }
}
