using Discord;
using Discord.Commands;
using Discord.WebSocket;
using System.Threading.Tasks;

public class ModerasyonModule : ModuleBase<SocketCommandContext>
{
    // !sil [sayı] komutu: Belirtilen miktarda mesajı topluca siler.
    [Command("sil")]
    [Summary("Belirtilen miktarda mesajı siler.")]
    [RequireUserPermission(GuildPermission.ManageMessages)] // Komutu kullananın 'Mesajları Yönet' yetkisi olmalı.
    [RequireBotPermission(GuildPermission.ManageMessages)] // Botun 'Mesajları Yönet' yetkisi olmalı.
    public async Task SilAsync(int miktar)
    {
        if (miktar <= 0)
        {
            await ReplyAsync ("❌ Lütfen 1 ile 100 arasında bir sayı girin.");
            return;
        }

        // 100'den fazla silmeyi engelle (Discord API sınırı)
        if (miktar > 100) miktar = 100;

        // Kanalın mesajlarını al (miktar + 1, !sil komutunun kendisini de silmek için)
        var mesajlar = await Context.Channel.GetMessagesAsync(miktar + 1).FlattenAsync();

        // Sadece 2 haftadan eski olmayan mesajları topluca silebilirsiniz.
        // Mesajları Yönet yetkisi olan bir SocketTextChannel olduğunu doğrula.
        if (Context.Channel is SocketTextChannel textChannel)
        {
            await textChannel.DeleteMessagesAsync(mesajlar);
            var bildirim = await ReplyAsync($"✅ **{mesajlar.Count() - 1}** adet mesaj başarıyla silindi.");

            // Bildirim mesajını 5 saniye sonra otomatik sil.
            await Task.Delay(5000);
            await bildirim.DeleteAsync();
        }
    }

    // !kick [kullanıcı] [sebep] komutu: Belirtilen kullanıcıyı sunucudan atar.
    [Command("kick")]
    [Summary("Bir kullanıcıyı sunucudan atar.")]
    [RequireUserPermission(GuildPermission.KickMembers)]
    [RequireBotPermission(GuildPermission.KickMembers)]
    public async Task KickAsync(SocketGuildUser kullanici, [Remainder] string sebep = "Sebep belirtilmedi.")
    {
        await kullanici.KickAsync(sebep);
        await ReplyAsync($"👢 **{kullanici.Username}** sunucudan atıldı. Sebep: *{sebep}*");
    }

    // !ban [kullanıcı] [sebep] komutu: Belirtilen kullanıcıyı sunucudan yasaklar.
    [Command("ban")]
    [Summary("Bir kullanıcıyı sunucudan yasaklar.")]
    [RequireUserPermission(GuildPermission.BanMembers)]
    [RequireBotPermission(GuildPermission.BanMembers)]
    public async Task BanAsync(SocketGuildUser kullanici, [Remainder] string sebep = "Sebep belirtilmedi.")
    {
        await kullanici.BanAsync(0, sebep); // 0 gün öncesine kadar olan mesajlarını sil.
        await ReplyAsync($"🔨 **{kullanici.Username}** sunucudan yasaklandı. Sebep: *{sebep}*");
    }
}