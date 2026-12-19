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
    public List<Kayit> GetList()
    {
        return _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs).OrderByDescending(k => k.Tarih).ToList();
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
            .Where(k => k.KullaniciId == kullaniciId).OrderByDescending(k => k.Tarih).ToList();
    }

    public Kayit? GetById(int id)
    {
        return _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs).FirstOrDefault(k => k.Id == id);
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
