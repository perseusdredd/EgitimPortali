using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Hubs;

// SIGNALR HUB: sunucu ile tarayıcı arasında kalıcı (WebSocket) bir bağlantı kurar.
// Bir öğrenci kursa yazılınca sunucu bu hub üzerinden yönetim paneline anında haber gönderir,
// admin sayfayı yenilemeden yeni kaydı, sayaçları ve grafiği canlı görür.
// [Authorize]: sadece Admin/Eğitmen rolündekiler bağlanabilir, öğrenciler bu kanalı dinleyemez.
[Authorize(Roles = "Admin,Egitmen")]
public class KayitHub : Hub
{
    public const string Grup = "yoneticiler";

    // Bağlanan yönetici "yoneticiler" grubuna alınır; mesajlar sadece bu gruba gider.
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, Grup);
        await base.OnConnectedAsync();
    }
}
