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

    // Tüm kurslar. Include = her kursla birlikte kategorisini de getir (SQL'deki JOIN)
    public List<Kurs> GetList()
    {
        return _db.Kurslar.Include(k => k.Kategori).ToList();
    }

    // Id'ye göre tek kurs, yoksa null
    public Kurs? GetById(int id)
    {
        return _db.Kurslar.Find(id);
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
