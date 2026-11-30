using EgitimPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Data;

// DbContext = Entity Framework'ün veritabanıyla konuşan sınıfı (CODE-FIRST: tablolar bu C# sınıflarından üretilir).
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Her DbSet veritabanında bir tablo olur: Kategoriler, Kurslar, Kullanicilar
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Kurs> Kurslar => Set<Kurs>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Kategori silinince kurslar sessizce silinmesin
        mb.Entity<Kurs>().HasOne(k => k.Kategori).WithMany(c => c.Kurslar)
            .HasForeignKey(k => k.KategoriId).OnDelete(DeleteBehavior.Restrict);

        // Başlangıç verisi (migration ile veritabanına yazılır)
        mb.Entity<Kategori>().HasData(new Kategori { Id = 1, Ad = "Yazılım" }, new Kategori { Id = 2, Ad = "Dil" });
        mb.Entity<Kurs>().HasData(
            new Kurs { Id = 1, Baslik = "C# Başlangıç", Aciklama = "Sıfırdan C#", Egitmen = "Ali Veli", Fiyat = 250, KategoriId = 1 },
            new Kurs { Id = 2, Baslik = "İngilizce A1", Aciklama = "Temel İngilizce", Egitmen = "Ayşe Yılmaz", Fiyat = 150, KategoriId = 2 });
        mb.Entity<Kullanici>().HasData(new Kullanici { Id = 1, Email = "admin@egitim.com", Sifre = "Admin123", Rol = "Admin" });
    }
}
