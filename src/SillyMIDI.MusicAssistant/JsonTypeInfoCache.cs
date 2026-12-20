using System.Text.Json.Serialization.Metadata;

namespace SillyMIDI.MusicAssistant;

internal static class JsonTypeInfoCache<T>
{
    public static readonly JsonTypeInfo<T> TypeInfo =
        MusicAssistantJsonContext.Default.GetTypeInfo(typeof(T)) as JsonTypeInfo<T>
        ?? throw new NotSupportedException($"Type '{typeof(T).FullName}' is not registered in {nameof(MusicAssistantJsonContext)}.");
}
