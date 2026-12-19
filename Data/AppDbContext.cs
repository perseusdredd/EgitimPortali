using EgitimPortali.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Data;

// DbContext = Entity Framework'ün veritabanıyla konuşan sınıfı (CODE-FIRST: tablolar bu C# sınıflarından üretilir).
// IdentityDbContext: ASP.NET Identity'nin tablolarını (AspNetUsers, AspNetRoles, AspNetUserRoles ...) de otomatik ekler.
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    // Her DbSet veritabanında bir tablo olur
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Kurs> Kurslar => Set<Kurs>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<Kayit> Kayitlar => Set<Kayit>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb); // Identity tablolarının ayarları

        // Kategori silinince kurslar sessizce silinmesin
        mb.Entity<Kurs>().HasOne(k => k.Kategori).WithMany(c => c.Kurslar)
            .HasForeignKey(k => k.KategoriId).OnDelete(DeleteBehavior.Restrict);

        // Kurs silinirse dersleri ve kayıtları da silinsin
        mb.Entity<Ders>().HasOne(d => d.Kurs).WithMany(k => k.Dersler)
            .HasForeignKey(d => d.KursId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Kayit>().HasOne(k => k.Kurs).WithMany(c => c.Kayitlar)
            .HasForeignKey(k => k.KursId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Kayit>().HasOne(k => k.Kullanici).WithMany(u => u.Kayitlar)
            .HasForeignKey(k => k.KullaniciId).OnDelete(DeleteBehavior.Cascade);

        // Aynı öğrenci aynı kursa iki kez yazılamaz (benzersiz indeks)
        mb.Entity<Kayit>().HasIndex(k => new { k.KullaniciId, k.KursId }).IsUnique();
    }
}
