using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Sipariş tablosunun repository'si. En önemli iş: sepeti onaylayıp "ödendi" siparişe çevirmek.
public class SiparisRepository
{
    private readonly AppDbContext _db;

    public SiparisRepository(AppDbContext db)
    {
        _db = db;
    }

    // Öğrencinin kendi siparişleri
    public List<Siparis> GetByKullanici(string kullaniciId)
    {
        return _db.Siparisler.Include(s => s.Kalemler).ThenInclude(i => i.Kurs)
            .Where(s => s.KullaniciId == kullaniciId).OrderByDescending(s => s.Tarih).ToList();
    }

    public Siparis? GetById(int id)
    {
        return _db.Siparisler.Include(s => s.Kullanici).Include(s => s.Kalemler).ThenInclude(i => i.Kurs).FirstOrDefault(s => s.Id == id);
    }

    // Yönetim paneli: tüm siparişler. Eğitmen verilirse yalnızca kendi kurslarının satırlarını içeren siparişler gelir.
    public List<Siparis> GetList(string? egitmenId = null)
    {
        var sorgu = _db.Siparisler.Include(s => s.Kullanici).Include(s => s.Kalemler).ThenInclude(i => i.Kurs).AsQueryable();
        if (egitmenId != null) sorgu = sorgu.Where(s => s.Kalemler.Any(i => i.Kurs!.EgitmenId == egitmenId));
        return sorgu.OrderByDescending(s => s.Tarih).ToList();
    }

    // SEPETİ ONAYLA (örnek ödeme): sepetteki her kurs için sipariş kalemi + kurs kaydı oluşturur, sepeti boşaltır.
    // Her şey tek işlemde (transaction) yapılır; hata olursa hiçbiri kaydedilmez.
    // Geriye (sipariş, yeni kayıtlar) döner; sepet boşsa null.
    public (Siparis Siparis, List<Kayit> Kayitlar)? SepetiOnayla(string kullaniciId)
    {
        using var islem = _db.Database.BeginTransaction();

        var sepet = _db.SepetOgeleri.Include(s => s.Kurs).Where(s => s.KullaniciId == kullaniciId).ToList();
        var mevcut = _db.Kayitlar.Where(k => k.KullaniciId == kullaniciId).Select(k => k.KursId).ToHashSet();
        // Yayından kalkmış ya da zaten kayıtlı olunan kurslar siparişe girmez
        var satilacak = sepet.Where(s => s.Kurs != null && s.Kurs.Yayinda && !mevcut.Contains(s.KursId)).ToList();

        _db.SepetOgeleri.RemoveRange(sepet); // geçerli ya da değil, sepet boşalır
        if (satilacak.Count == 0)
        {
            _db.SaveChanges();
            islem.Commit();
            return null;
        }

        var siparis = new Siparis { KullaniciId = kullaniciId, Tarih = DateTime.Now, Durum = "Ödendi" };
        var kayitlar = new List<Kayit>();
        foreach (var s in satilacak)
        {
            siparis.Kalemler.Add(new SiparisKalemi { KursId = s.KursId, Kurs = s.Kurs, Fiyat = s.Kurs!.Fiyat });
            var kayit = new Kayit { KullaniciId = kullaniciId, KursId = s.KursId, Kurs = s.Kurs, Tarih = siparis.Tarih, Ilerleme = 0 };
            kayitlar.Add(kayit);
            _db.Kayitlar.Add(kayit);
        }
        siparis.Toplam = siparis.Kalemler.Sum(i => i.Fiyat);
        _db.Siparisler.Add(siparis);
        _db.SaveChanges();
        islem.Commit();
        return (siparis, kayitlar);
    }
}
