using System.Security.Claims;
using EgitimPortali.Models;

namespace EgitimPortali.Helpers;

// YETKİ KURALI (tek yerde): Admin her kursu, Eğitmen yalnızca KENDİ kurslarını düzenleyebilir.
public static class KursYetki
{
    public static bool Duzenleyebilir(ClaimsPrincipal kullanici, string? kullaniciId, Kurs kurs)
    {
        if (kullanici.IsInRole("Admin")) return true;
        return kullanici.IsInRole("Egitmen") && kullaniciId != null && kurs.EgitmenId == kullaniciId;
    }

    // Panel listelerinde filtre için: Eğitmense kendi numarası, Admin ise null (hepsini görür)
    public static string? EgitmenFiltresi(ClaimsPrincipal kullanici, string? kullaniciId)
    {
        return kullanici.IsInRole("Admin") ? null : kullaniciId;
    }
}
