using SillyMIDI.MusicAssistant.Messages;

namespace SillyMIDI.MusicAssistant;

public static class ClientHelpers
{
    internal static Message JustCommand(string command) => new(command);

    internal static Message JustId(string command, string id, string idLabel = "item_id")
        => new Message(command).AddRequired(idLabel, id);

    internal static Message JustId(string command, bool value, string label)
        => new Message(command).Add(label, value);

    internal static Message JustId(string command, int value, string label)
        => new Message(command).Add(label, value);

    internal static Message IdAndProvider(string command, string id, string provider)
        => new Message(command)
            .AddRequired("item_id", id)
            .AddRequired("provider_instance_id_or_domain", provider);
}
