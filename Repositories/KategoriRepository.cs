using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Repositories;

// Kategori tablosunun repository'si (KursRepository ile aynı mantık)
public class KategoriRepository
{
    private readonly AppDbContext _db;

    public KategoriRepository(AppDbContext db)
    {
        _db = db;
    }

    // Kategoriler, her birinin kurs listesiyle birlikte (kurs sayısını göstermek için)
    public List<Kategori> GetList()
    {
        return _db.Kategoriler.Include(k => k.Kurslar).OrderBy(k => k.Ad).ToList();
    }

    public Kategori? GetById(int id)
    {
        return _db.Kategoriler.Find(id);
    }

    public void Add(Kategori model)
    {
        _db.Kategoriler.Add(model);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var kategori = GetById(id);
        if (kategori != null)
        {
            _db.Kategoriler.Remove(kategori);
            _db.SaveChanges();
        }
    }
}
