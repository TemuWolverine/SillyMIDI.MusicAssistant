using SillyMIDI.MusicAssistant;
using SillyMIDI.MusicAssistant.Helpers;
using SillyMIDI.MusicAssistant.Models.Enums;
using SillyMIDI.MusicAssistant.RpcExtensions;
using SillyMIDI.MusicAssistant.WsExtensions;

if (args.Length < 3)
{
    Console.WriteLine("Usage: SillyMIDI.MusicAssistant.Demo <serverUrl> <username> <password>");
    return;
}

var serverUrl = args[0];
var username = args[1];
var password = args[2];

await using var client = new MusicAssistantClient(serverUrl);
var login = await client.WithRpc().LoginRestAsync(username, password);
if (login?.Token is null)
{
    Console.WriteLine("Login failed.");
    return;
}

client.SetToken(login.Token);
var connected = await client.WithWs().ConnectAsync();
Console.WriteLine($"Connected: {connected}, Server: {client.WithWs().ServerInfo?.ServerVersion}");

var me = await client.WithWs().AuthMeAsync();
Console.WriteLine($"Signed in as: {me.Result?.DisplayName ?? me.Result?.Username}");

var players = await client.WithWs().PlayersAllAsync();
Console.WriteLine($"Players: {players.Result?.Count ?? 0}");

var favorites = await client.WithWs().GetFavoritesAsync(MediaType.Track, limit: 5);
Console.WriteLine($"Favorite tracks fetched: {favorites.Tracks.Count}");
