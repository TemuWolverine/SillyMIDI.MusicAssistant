using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using SillyMIDI.MusicAssistant.Messages;

namespace SillyMIDI.MusicAssistant.WsExtensions;

public static partial class MusicAssistantClientWsExtensions
{

    private static Action<string> Deserialise<T>(Action<T> responseHandler)
    {
        void d(string r)
        {
            if (MusicAssistantJsonContext.Default.GetTypeInfo(typeof(T)) is not JsonTypeInfo<T> typeInfo)
                return;

            var y = JsonSerializer.Deserialize(r, typeInfo);
            if (y != null)
                responseHandler(y);
        }

        return d;
    }
    internal static Task<T> SendAsync<T>(MusicAssistantClientWs client, MessageBase message)
    {
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            client.Send<T>(message, (Action<string>)((response) =>
            {
                try
                {
                    if (MusicAssistantJsonContext.Default.GetTypeInfo(typeof(T)) is not JsonTypeInfo<T> typeInfo)
                        return;

                    var result = JsonSerializer.Deserialize(response, typeInfo);
                    if (result != null)
                        tcs.TrySetResult(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Deserialization error: {ex.Message}");
                    tcs.TrySetException(ex);
                }
            }));
        }
        catch (Exception ex)
        {
            tcs.TrySetException(ex);
        }
        return tcs.Task;
    }
}