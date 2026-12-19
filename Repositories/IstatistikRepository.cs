using EgitimPortali.Data;
using EgitimPortali.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Yönetim paneli özet sayfasının rakamlarını hesaplar (sadece okuma yapar).
public class IstatistikRepository
{
    private readonly AppDbContext _db;

    public IstatistikRepository(AppDbContext db)
    {
        _db = db;
    }

    // Panel ana sayfası için tüm rakamlar tek nesnede toplanır
    public PanelViewModel GetPanel()
    {
        var simdi = DateTime.Now;
        var ayBasi = new DateTime(simdi.Year, simdi.Month, 1);
        var yilOnce = ayBasi.AddMonths(-11);

        var model = new PanelViewModel
        {
            ToplamKurs = _db.Kurslar.Count(),
            YayindakiKurs = _db.Kurslar.Count(k => k.Yayinda),
            ToplamOgrenci = _db.Users.Count(),
            ToplamKayit = _db.Kayitlar.Count(),
            BuAyKayit = _db.Kayitlar.Count(k => k.Tarih >= ayBasi),
            GecenAyKayit = _db.Kayitlar.Count(k => k.Tarih >= ayBasi.AddMonths(-1) && k.Tarih <= simdi.AddMonths(-1)), // geçen ayın aynı gününe kadar (adil karşılaştırma)
            OrtIlerleme = _db.Kayitlar.Any() ? (int)Math.Round(_db.Kayitlar.Average(k => (double)k.Ilerleme)) : 0
        };

        // Son 12 ayın kayıt sayıları (sütun grafik): ay ay gruplanır, kayıt olmayan aylar 0 yazılır
        var gruplar = _db.Kayitlar.Where(k => k.Tarih >= yilOnce)
            .GroupBy(k => new { k.Tarih.Year, k.Tarih.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Adet = g.Count() }).ToList();
        for (int i = 0; i < 12; i++)
        {
            var ay = yilOnce.AddMonths(i);
            var adet = gruplar.FirstOrDefault(g => g.Year == ay.Year && g.Month == ay.Month)?.Adet ?? 0;
            model.AylikKayit.Add(new AylikKayit { Etiket = ay.ToString("MMM", new System.Globalization.CultureInfo("tr-TR")), Adet = adet });
        }

        // Kategori dağılımı: hangi kategoriye kaç kayıt yapılmış
        model.KategoriDagilim = _db.Kategoriler
            .Select(c => new KategoriDagilim { Ad = c.Ad, KursSayisi = c.Kurslar.Count, KayitSayisi = c.Kurslar.SelectMany(k => k.Kayitlar).Count() })
            .OrderByDescending(c => c.KayitSayisi).ToList();

        // En popüler 5 kurs
        model.PopulerKurslar = _db.Kurslar.Include(k => k.Kategori).Include(k => k.Kayitlar)
            .OrderByDescending(k => k.Kayitlar.Count).Take(5).ToList();

        model.SonKayitlar = _db.Kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs)
            .OrderByDescending(k => k.Tarih).Take(6).ToList();
        return model;
    }
}
