using Discord.Commands;
using System.Threading.Tasks;

public class EglenceModule : ModuleBase<SocketCommandContext>
{
    [Command("merhaba")]
    public async Task MerhabaAsync()
    {
        await ReplyAsync($"Merhaba {Context.User.Username}! MRX - TEAM botu görev başında. ✨");
    }

    [Command("ping")]
    public async Task PingAsync()
    {
        await ReplyAsync($"Pong! 🏓 Gecikme: **{Context.Client.Latency}ms**");
    }
}