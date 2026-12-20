#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;
using SillyMIDI.MusicAssistant.Converters;

namespace SillyMIDI.MusicAssistant.Models.Enums;

[JsonConverter(typeof(ScopeJsonConverter))]
public enum Scope
{
    Unknown,
    All,
    LibraryRead,
    LibraryWrite,
    LibraryManage,
    PlayersRead,
    PlayersControl,
    QueuesRead,
    QueuesControl,
    ProvidersRead,
    ConfigPlayersRead,
    ConfigPlayersWrite,
    ConfigProvidersRead,
    ConfigProvidersWrite,
    ConfigProvidersOwn,
    ConfigCoreRead,
    ConfigCoreWrite,
    UsersRead,
    UsersManage,
    UsersImpersonate,
    UsersInvite,
    SystemRead,
    SystemManage,
}

internal sealed class ScopeJsonConverter : JsonConverter<Scope>
{
    public override Scope Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString() switch
            {
                "*" => Scope.All,
                "library.read" => Scope.LibraryRead,
                "library.write" => Scope.LibraryWrite,
                "library.manage" => Scope.LibraryManage,
                "players.read" => Scope.PlayersRead,
                "players.control" => Scope.PlayersControl,
                "queues.read" => Scope.QueuesRead,
                "queues.control" => Scope.QueuesControl,
                "providers.read" => Scope.ProvidersRead,
                "config.players.read" => Scope.ConfigPlayersRead,
                "config.players.write" => Scope.ConfigPlayersWrite,
                "config.providers.read" => Scope.ConfigProvidersRead,
                "config.providers.write" => Scope.ConfigProvidersWrite,
                "config.providers.own" => Scope.ConfigProvidersOwn,
                "config.core.read" => Scope.ConfigCoreRead,
                "config.core.write" => Scope.ConfigCoreWrite,
                "users.read" => Scope.UsersRead,
                "users.manage" => Scope.UsersManage,
                "users.impersonate" => Scope.UsersImpersonate,
                "users.invite" => Scope.UsersInvite,
                "system.read" => Scope.SystemRead,
                "system.manage" => Scope.SystemManage,
                "unknown" => Scope.Unknown,
                _ => Scope.Unknown
            };
        }
        if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var num))
        {
            return num.ToString(System.Globalization.CultureInfo.InvariantCulture) switch
            {
                "*" => Scope.All,
                "library.read" => Scope.LibraryRead,
                "library.write" => Scope.LibraryWrite,
                "library.manage" => Scope.LibraryManage,
                "players.read" => Scope.PlayersRead,
                "players.control" => Scope.PlayersControl,
                "queues.read" => Scope.QueuesRead,
                "queues.control" => Scope.QueuesControl,
                "providers.read" => Scope.ProvidersRead,
                "config.players.read" => Scope.ConfigPlayersRead,
                "config.players.write" => Scope.ConfigPlayersWrite,
                "config.providers.read" => Scope.ConfigProvidersRead,
                "config.providers.write" => Scope.ConfigProvidersWrite,
                "config.providers.own" => Scope.ConfigProvidersOwn,
                "config.core.read" => Scope.ConfigCoreRead,
                "config.core.write" => Scope.ConfigCoreWrite,
                "users.read" => Scope.UsersRead,
                "users.manage" => Scope.UsersManage,
                "users.impersonate" => Scope.UsersImpersonate,
                "users.invite" => Scope.UsersInvite,
                "system.read" => Scope.SystemRead,
                "system.manage" => Scope.SystemManage,
                "unknown" => Scope.Unknown,
                _ => Scope.Unknown
            };
        }
        return Scope.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, Scope value, JsonSerializerOptions options)
    {
        var text = value switch
        {
            Scope.All => "*",
            Scope.LibraryRead => "library.read",
            Scope.LibraryWrite => "library.write",
            Scope.LibraryManage => "library.manage",
            Scope.PlayersRead => "players.read",
            Scope.PlayersControl => "players.control",
            Scope.QueuesRead => "queues.read",
            Scope.QueuesControl => "queues.control",
            Scope.ProvidersRead => "providers.read",
            Scope.ConfigPlayersRead => "config.players.read",
            Scope.ConfigPlayersWrite => "config.players.write",
            Scope.ConfigProvidersRead => "config.providers.read",
            Scope.ConfigProvidersWrite => "config.providers.write",
            Scope.ConfigProvidersOwn => "config.providers.own",
            Scope.ConfigCoreRead => "config.core.read",
            Scope.ConfigCoreWrite => "config.core.write",
            Scope.UsersRead => "users.read",
            Scope.UsersManage => "users.manage",
            Scope.UsersImpersonate => "users.impersonate",
            Scope.UsersInvite => "users.invite",
            Scope.SystemRead => "system.read",
            Scope.SystemManage => "system.manage",
            _ => "unknown"
        };
        writer.WriteStringValue(text);
    }
}
