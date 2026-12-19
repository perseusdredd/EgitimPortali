using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Kayit (öğrenci-kurs) tablosunun repository'si
public class KayitRepository
{
    private readonly AppDbContext _db;

    public KayitRepository(AppDbContext db)
    {
        _db = db;
    }

    // Yönetim paneli: tüm kayıtlar, en yeni en üstte
    public List<Kayit> GetList(string? egitmenId = null)
    {
        var sorgu = _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs).AsQueryable();
        if (egitmenId != null) sorgu = sorgu.Where(k => k.Kurs!.EgitmenId == egitmenId);
        return sorgu.OrderByDescending(k => k.Tarih).ToList();
    }

    // Panelde "son kayıtlar" kutusu için
    public List<Kayit> GetSon(int adet)
    {
        return _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs)
            .OrderByDescending(k => k.Tarih).Take(adet).ToList();
    }

    // Bir öğrencinin "Kurslarım" listesi
    public List<Kayit> GetByKullanici(string kullaniciId)
    {
        return _db.Kayitlar.Include(k => k.Kurs).ThenInclude(c => c!.Kategori)
            .Include(k => k.Kurs).ThenInclude(c => c!.Dersler)
            .Include(k => k.Izlemeler)
            .Where(k => k.KullaniciId == kullaniciId).OrderByDescending(k => k.Tarih).ToList();
    }

    public Kayit? GetById(int id)
    {
        return _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs).FirstOrDefault(k => k.Id == id);
    }

    // Ders oynatıcı sayfası: kayıt + kurs + dersler + izlenenler
    public Kayit? GetOynatici(int id)
    {
        return _db.Kayitlar.Include(k => k.Kurs).ThenInclude(c => c!.Dersler).Include(k => k.Izlemeler)
            .FirstOrDefault(k => k.Id == id);
    }

    // Bir ders sonuna kadar izlenince: izleme kaydı eklenir (zaten varsa tekrar eklenmez),
    // ilerleme = izlenen ders sayısı / toplam ders sayısı olarak yeniden hesaplanır.
    public (int Izlenen, int Toplam, int Ilerleme) DersiTamamla(Kayit kayit, int dersId)
    {
        if (!_db.DersIzlemeleri.Any(i => i.KayitId == kayit.Id && i.DersId == dersId))
        {
            _db.DersIzlemeleri.Add(new DersIzleme { KayitId = kayit.Id, DersId = dersId });
            _db.SaveChanges();
        }
        int toplam = _db.Dersler.Count(d => d.KursId == kayit.KursId);
        int izlenen = _db.DersIzlemeleri.Count(i => i.KayitId == kayit.Id);
        kayit.Ilerleme = toplam == 0 ? 0 : izlenen * 100 / toplam;
        _db.Kayitlar.Update(kayit);
        _db.SaveChanges();
        return (izlenen, toplam, kayit.Ilerleme);
    }

    // Öğrenci bu kursa zaten kayıtlı mı?
    public Kayit? Get(string kullaniciId, int kursId)
    {
        return _db.Kayitlar.FirstOrDefault(k => k.KullaniciId == kullaniciId && k.KursId == kursId);
    }

    public void Add(Kayit model)
    {
        _db.Kayitlar.Add(model);
        _db.SaveChanges();
    }

    public void Update(Kayit model)
    {
        _db.Kayitlar.Update(model);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var kayit = _db.Kayitlar.Find(id);
        if (kayit != null)
        {
            _db.Kayitlar.Remove(kayit);
            _db.SaveChanges();
        }
    }
}
