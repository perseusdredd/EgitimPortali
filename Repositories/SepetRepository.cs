using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Sepet tablosunun repository'si
public class SepetRepository
{
    private readonly AppDbContext _db;

    public SepetRepository(AppDbContext db)
    {
        _db = db;
    }

    // Kullanıcının sepeti (kurs ve kategorisiyle)
    public List<SepetOgesi> GetList(string kullaniciId)
    {
        return _db.SepetOgeleri.Include(s => s.Kurs).ThenInclude(k => k!.Kategori)
            .Where(s => s.KullaniciId == kullaniciId).OrderBy(s => s.Tarih).ToList();
    }

    public int Count(string? kullaniciId)
    {
        return kullaniciId == null ? 0 : _db.SepetOgeleri.Count(s => s.KullaniciId == kullaniciId);
    }

    // Sepetteki kurs numaraları (kurs sayfalarında "sepette" durumunu göstermek için)
    public HashSet<int> KursIdleri(string kullaniciId)
    {
        return _db.SepetOgeleri.Where(s => s.KullaniciId == kullaniciId).Select(s => s.KursId).ToHashSet();
    }

    public bool Var(string kullaniciId, int kursId)
    {
        return _db.SepetOgeleri.Any(s => s.KullaniciId == kullaniciId && s.KursId == kursId);
    }

    public void Add(SepetOgesi model)
    {
        _db.SepetOgeleri.Add(model);
        _db.SaveChanges();
    }

    public void Delete(string kullaniciId, int kursId)
    {
        var satir = _db.SepetOgeleri.FirstOrDefault(s => s.KullaniciId == kullaniciId && s.KursId == kursId);
        if (satir != null)
        {
            _db.SepetOgeleri.Remove(satir);
            _db.SaveChanges();
        }
    }
}
