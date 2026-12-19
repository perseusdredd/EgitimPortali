using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace EgitimPortali.Hubs;

// SIGNALR HUB: sunucu ile tarayıcı arasında kalıcı (WebSocket) bir bağlantı kurar.
// Bir öğrenci sepeti onaylayıp kursa yazılınca sunucu bu hub üzerinden yönetim paneline anında haber gönderir,
// yönetici sayfayı yenilemeden yeni kaydı, sayaçları, geliri ve grafiği canlı görür.
// [Authorize]: sadece Admin/Eğitmen rolündekiler bağlanabilir, öğrenciler bu kanalı dinleyemez.
[Authorize(Roles = "Admin,Egitmen")]
public class KayitHub : Hub
{
    public const string Grup = "yoneticiler";                       // adminlerin grubu: her kaydı görür
    public static string EgitmenGrubu(string id) => "egitmen-" + id; // eğitmenin grubu: sadece kendi kurslarının kaydını görür

    public override async Task OnConnectedAsync()
    {
        if (Context.User!.IsInRole("Admin"))
            await Groups.AddToGroupAsync(Context.ConnectionId, Grup);
        else
        {
            var id = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (id != null) await Groups.AddToGroupAsync(Context.ConnectionId, EgitmenGrubu(id));
        }
        await base.OnConnectedAsync();
    }
}
