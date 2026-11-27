using Discord;
using Discord.WebSocket;
using Discord.Commands;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    private DiscordSocketClient _client = null!;
    private CommandService _commands = null!;
    private IServiceProvider _services = null!;
    private CommandHandler _handler = null!;

    // Programın giriş noktası
    public static Task Main(string[] args) => new Program().MainAsync();

    public async Task MainAsync()
    {
        // Botun temel ayarları (Gateway Intents - Hangi verileri alabileceği)
        var config = new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent,
        };

        _client = new DiscordSocketClient(config);
        _commands = new CommandService();

        // Servisleri kaydediyoruz (İleride kullanacağız)
        _services = new ServiceCollection()
            .AddSingleton(_client)
            .AddSingleton(_commands)
            .BuildServiceProvider();

        _handler = new CommandHandler(_client, _commands, _services);
        await _handler.InstallCommandsAsync();

        // Log mesajlarını terminale yazdırmak için
        _client.Log += LogAsync;
        _client.UserJoined += AnnounceUserJoined;
        _client.UserLeft += AnnounceUserLeft;

        // BURAYA TOKEN GELECEK
        var token = "BURAYA_TOKEN_GELECEK";

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        // Botun kapanmaması için sonsuz döngü
        await Task.Delay(-1);
    }

    private Task LogAsync(LogMessage log)
    {
        Console.WriteLine(log.ToString());
        return Task.CompletedTask;
    }

    private async Task AnnounceUserJoined(SocketGuildUser user)
    {
        // Mesajın gönderileceği kanalın adını buraya yaz (Örn: "gelen-giden" veya "hoşgeldin")
        var channel = user.Guild.TextChannels.FirstOrDefault(x => x.Name == "👋・giriş");

        if (channel != null)
        {
            await channel.SendMessageAsync($"Hoş geldin {user.Mention}! Seninle birlikte **{user.Guild.MemberCount}** kişi oldu. 🎉");
        }
    }

    private async Task AnnounceUserLeft(SocketGuild guild, SocketUser user)
    {
        // Mesajın gönderileceği kanal adı (Hoş geldin ile aynı olabilir)
        var channel = guild.TextChannels.FirstOrDefault(x => x.Name == "🚪・çıkış");

        if (channel != null)
        {
            await channel.SendMessageAsync($"**{user.Username}** sunucudan ayrıldı. Görüşürüz! ✋");
        }
    }
}