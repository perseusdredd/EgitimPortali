using EgitimPortali.Models;

namespace EgitimPortali.ViewModels;

// Üye listesindeki bir satır (kullanıcı + rolleri)
public class KullaniciSatir
{
    public AppUser Kullanici { get; set; } = null!;
    public IList<string> Roller { get; set; } = new List<string>();
    public int KayitSayisi { get; set; }
}

// Rol atama formu: tüm roller + kullanıcının sahip olduğu roller
public class KullaniciRolViewModel
{
    public string Id { get; set; } = "";
    public string AdSoyad { get; set; } = "";
    public string Email { get; set; } = "";
    public List<string> Roller { get; set; } = new();
    public List<string> SecilenRoller { get; set; } = new();
}
