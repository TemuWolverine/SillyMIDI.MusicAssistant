using System.Text.Json;

namespace SillyMIDI.MusicAssistant.Responses;

/// <summary>
/// Legacy unconstrained response envelope backed by <see cref="JsonElement"/> for trim/AOT safety.
/// </summary>
public class TempResponse : ResponseBase<JsonElement>
{
}
