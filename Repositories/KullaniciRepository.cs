using EgitimPortali.Data;
using EgitimPortali.Models;

namespace EgitimPortali.Repositories;

// Kullanici tablosunun repository'si: giriş için kullanıcıyı bulur
public class KullaniciRepository
{
    private readonly AppDbContext _db;

    public KullaniciRepository(AppDbContext db)
    {
        _db = db;
    }

    // E-posta ve şifre eşleşen kullanıcıyı döner, yoksa null
    public Kullanici? Login(string email, string sifre)
    {
        return _db.Kullanicilar.FirstOrDefault(k => k.Email == email && k.Sifre == sifre);
    }
}
