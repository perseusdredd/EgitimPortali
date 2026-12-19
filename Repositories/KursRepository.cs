using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// REPOSITORY: Kurs tablosuyla ilgili tüm veritabanı işleri burada toplanır.
// Controller veritabanını doğrudan görmez, sadece bu sınıfın metotlarını çağırır.
public class KursRepository
{
    private readonly AppDbContext _db; // veritabanı bağlantısı (DI ile gelir)

    public KursRepository(AppDbContext db)
    {
        _db = db;
    }

    // YÖNETİM PANELİ için tüm kurslar (yayında olmayanlar dahil). Include = kategorisini de getir (SQL'deki JOIN)
    // Eğitmen numarası verilirse sadece o eğitmenin kursları gelir (eğitmen yalnızca kendi kurslarını görür/düzenler)
    public List<Kurs> GetList(string? egitmenId = null)
    {
        var sorgu = _db.Kurslar.Include(k => k.Kategori).Include(k => k.Kayitlar).Include(k => k.Dersler).AsQueryable();
        if (egitmenId != null) sorgu = sorgu.Where(k => k.EgitmenId == egitmenId);
        return sorgu.OrderByDescending(k => k.Id).ToList();
    }

    // KULLANICI KATALOĞU: sadece yayındaki kurslar; arama kelimesi, kategori ve seviyeye göre süzülür
    public List<Kurs> GetKatalog(string? ara = null, int? kategoriId = null, string? seviye = null)
    {
        var sorgu = _db.Kurslar.Include(k => k.Kategori).Include(k => k.Kayitlar).Where(k => k.Yayinda);
        if (!string.IsNullOrWhiteSpace(ara))
            sorgu = sorgu.Where(k => k.Baslik.Contains(ara) || k.Aciklama.Contains(ara) || k.Egitmen.Contains(ara));
        if (kategoriId.HasValue && kategoriId > 0)
            sorgu = sorgu.Where(k => k.KategoriId == kategoriId);
        if (!string.IsNullOrWhiteSpace(seviye))
            sorgu = sorgu.Where(k => k.Seviye == seviye);
        return sorgu.OrderByDescending(k => k.Kayitlar.Count).ThenBy(k => k.Baslik).ToList();
    }

    // Ana sayfada gösterilecek en popüler kurslar
    public List<Kurs> GetPopuler(int adet)
    {
        return _db.Kurslar.Include(k => k.Kategori).Include(k => k.Kayitlar).Where(k => k.Yayinda)
            .OrderByDescending(k => k.Kayitlar.Count).Take(adet).ToList();
    }

    // Detay sayfası: kurs + kategorisi + dersleri + kayıt sayısı
    public Kurs? GetDetay(int id)
    {
        return _db.Kurslar.Include(k => k.Kategori).Include(k => k.Dersler).Include(k => k.Kayitlar)
            .FirstOrDefault(k => k.Id == id);
    }

    // Id'ye göre tek kurs, yoksa null
    public Kurs? GetById(int id)
    {
        return _db.Kurslar.Find(id);
    }

    // Bu kurs daha önce satılmış mı? (satılmış kurs silinemez, taslağa alınır)
    public bool SatilmisMi(int kursId)
    {
        return _db.SiparisKalemleri.Any(i => i.KursId == kursId);
    }

    // Bu kategoride kurs var mı? (kategori silerken kontrol için)
    public bool KategoridaKursVarMi(int kategoriId)
    {
        return _db.Kurslar.Any(k => k.KategoriId == kategoriId);
    }

    // SaveChanges() çağrılmadan değişiklik veritabanına yazılmaz
    public void Add(Kurs model)
    {
        _db.Kurslar.Add(model);
        _db.SaveChanges();
    }

    public void Update(Kurs model)
    {
        _db.Kurslar.Update(model);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var kurs = GetById(id);
        if (kurs != null)
        {
            _db.Kurslar.Remove(kurs);
            _db.SaveChanges();
        }
    }
}
