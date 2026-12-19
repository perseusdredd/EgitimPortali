using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Ders (kurs içindeki video) tablosunun repository'si
public class DersRepository
{
    private readonly AppDbContext _db;

    public DersRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Ders> GetByKurs(int kursId)
    {
        return _db.Dersler.Where(d => d.KursId == kursId).OrderBy(d => d.Sira).ToList();
    }

    public Ders? GetById(int id)
    {
        return _db.Dersler.Include(d => d.Kurs).FirstOrDefault(d => d.Id == id);
    }

    // Kursa eklenecek yeni dersin varsayılan sıra numarası
    public int SonrakiSira(int kursId)
    {
        return (_db.Dersler.Where(d => d.KursId == kursId).Max(d => (int?)d.Sira) ?? 0) + 1;
    }

    public void Add(Ders model)
    {
        _db.Dersler.Add(model);
        _db.SaveChanges();
        IlerlemeleriYenile(model.KursId);
    }

    public void Update(Ders model)
    {
        _db.Entry(model).State = EntityState.Modified; // sadece bu dersi güncelle (bağlı kurs kaydına dokunma)
        _db.SaveChanges();
    }

    // Ders silinince o dersin izleme kayıtları da silinir ve öğrencilerin ilerleme yüzdesi yeniden hesaplanır
    public void Delete(int id)
    {
        var ders = _db.Dersler.Find(id);
        if (ders == null) return;
        _db.DersIzlemeleri.RemoveRange(_db.DersIzlemeleri.Where(i => i.DersId == id));
        _db.Dersler.Remove(ders);
        _db.SaveChanges();
        IlerlemeleriYenile(ders.KursId);
    }

    // Ders eklenip silinince toplam ders sayısı değişir: kursa kayıtlı herkesin yüzdesi = izlenen / toplam
    private void IlerlemeleriYenile(int kursId)
    {
        int toplam = _db.Dersler.Count(d => d.KursId == kursId);
        foreach (var k in _db.Kayitlar.Where(k => k.KursId == kursId).Include(k => k.Izlemeler).ToList())
            k.Ilerleme = toplam == 0 ? 0 : Math.Min(100, k.Izlemeler.Count * 100 / toplam);
        _db.SaveChanges();
    }
}
