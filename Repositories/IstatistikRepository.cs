using EgitimPortali.Data;
using EgitimPortali.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Yönetim paneli özet sayfasının rakamlarını hesaplar (sadece okuma yapar).
// egitmenId verilirse (giriş yapan Eğitmense) tüm rakamlar yalnızca o eğitmenin kurslarına göre hesaplanır.
public class IstatistikRepository
{
    private readonly AppDbContext _db;

    public IstatistikRepository(AppDbContext db)
    {
        _db = db;
    }

    public PanelViewModel GetPanel(string? egitmenId = null)
    {
        var simdi = DateTime.Now;
        var ayBasi = new DateTime(simdi.Year, simdi.Month, 1);
        var yilOnce = ayBasi.AddMonths(-11);

        // Kapsam: admin için hepsi, eğitmen için sadece kendi kursları / o kursların kayıtları ve satışları
        var kurslar = _db.Kurslar.Where(k => egitmenId == null || k.EgitmenId == egitmenId);
        var kayitlar = _db.Kayitlar.Where(k => egitmenId == null || k.Kurs!.EgitmenId == egitmenId);
        var satislar = _db.SiparisKalemleri.Where(i => egitmenId == null || i.Kurs!.EgitmenId == egitmenId);

        var model = new PanelViewModel
        {
            EgitmenGorunumu = egitmenId != null,
            ToplamKurs = kurslar.Count(),
            YayindakiKurs = kurslar.Count(k => k.Yayinda),
            // admin: tüm üyeler; eğitmen: kendi kurslarına kayıtlı farklı öğrenciler
            ToplamOgrenci = egitmenId == null ? _db.Users.Count() : kayitlar.Select(k => k.KullaniciId).Distinct().Count(),
            ToplamKayit = kayitlar.Count(),
            BuAyKayit = kayitlar.Count(k => k.Tarih >= ayBasi),
            GecenAyKayit = kayitlar.Count(k => k.Tarih >= ayBasi.AddMonths(-1) && k.Tarih <= simdi.AddMonths(-1)), // geçen ayın aynı gününe kadar (adil karşılaştırma)
            OrtIlerleme = kayitlar.Any() ? (int)Math.Round(kayitlar.Average(k => (double)k.Ilerleme)) : 0,
            ToplamGelir = satislar.Sum(i => (int?)i.Fiyat) ?? 0,
            BuAyGelir = satislar.Where(i => i.Siparis!.Tarih >= ayBasi).Sum(i => (int?)i.Fiyat) ?? 0
        };

        // Son 12 ayın kayıt sayıları (sütun grafik): ay ay gruplanır, kayıt olmayan aylar 0 yazılır
        var gruplar = kayitlar.Where(k => k.Tarih >= yilOnce)
            .GroupBy(k => new { k.Tarih.Year, k.Tarih.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Adet = g.Count() }).ToList();
        for (int i = 0; i < 12; i++)
        {
            var ay = yilOnce.AddMonths(i);
            var adet = gruplar.FirstOrDefault(g => g.Year == ay.Year && g.Month == ay.Month)?.Adet ?? 0;
            model.AylikKayit.Add(new AylikKayit { Etiket = ay.ToString("MMM", new System.Globalization.CultureInfo("tr-TR")), Adet = adet });
        }

        // Kategori dağılımı: hangi kategoriye kaç kayıt yapılmış (sadece kapsamdaki kurslar)
        model.KategoriDagilim = _db.Kategoriler
            .Select(c => new KategoriDagilim
            {
                Ad = c.Ad,
                KursSayisi = c.Kurslar.Count(k => egitmenId == null || k.EgitmenId == egitmenId),
                KayitSayisi = c.Kurslar.Where(k => egitmenId == null || k.EgitmenId == egitmenId).SelectMany(k => k.Kayitlar).Count()
            })
            .Where(c => c.KursSayisi > 0)
            .OrderByDescending(c => c.KayitSayisi).ToList();

        // En popüler 5 kurs
        model.PopulerKurslar = kurslar.Include(k => k.Kategori).Include(k => k.Kayitlar)
            .OrderByDescending(k => k.Kayitlar.Count).Take(5).ToList();

        model.SonKayitlar = kayitlar.Include(k => k.Kullanici).Include(k => k.Kurs)
            .OrderByDescending(k => k.Tarih).Take(6).ToList();
        return model;
    }
}
