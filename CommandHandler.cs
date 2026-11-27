using Discord;
using Discord.Commands;
using Discord.WebSocket;
using System.Reflection;

public class CommandHandler
{
    private readonly DiscordSocketClient _client = null!;
    private readonly CommandService _commands = null!;
    private readonly IServiceProvider _services = null!;

    public CommandHandler(DiscordSocketClient client, CommandService commands, IServiceProvider services)
    {
        _client = client;
        _commands = commands;
        _services = services;
    }

    public async Task InstallCommandsAsync()
    {
        // Mesaj gelince bu fonksiyon çalışacak
        _client.MessageReceived += HandleCommandAsync;

        // Modules klasöründeki komutları yükle
        await _commands.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
    }

    private async Task HandleCommandAsync(SocketMessage messageParam)
    {
        var message = messageParam as SocketUserMessage;
        if (message == null) return;

        int argPos = 0;

        // Mesaj "!" ile başlıyorsa veya bot etiketlenmişse komut olarak algıla
        if (!(message.HasCharPrefix('!', ref argPos) ||
            message.HasMentionPrefix(_client.CurrentUser, ref argPos)) ||
            message.Author.IsBot)
            return;
        
        var context = new SocketCommandContext(_client, message);

        // Komutu çalıştır
        await _commands.ExecuteAsync(context, argPos, _services);
    }
}