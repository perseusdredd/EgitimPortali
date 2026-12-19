using Microsoft.AspNetCore.Identity;

namespace EgitimPortali.Models;

// ASP.NET IDENTITY: IdentityUser hazır bir kullanıcı sınıfıdır (Id, Email, PasswordHash, UserName ... içerir).
// Biz ona AdSoyad ve KayitTarihi ekleyerek genişletiyoruz. Şifre veritabanına düz yazı değil, hash olarak kaydedilir.
public class AppUser : IdentityUser
{
    public string AdSoyad { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public List<Kayit> Kayitlar { get; set; } = new(); // öğrencinin kayıt olduğu kurslar
}
