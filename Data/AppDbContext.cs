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
    public DbSet<DersIzleme> DersIzlemeleri => Set<DersIzleme>();
    public DbSet<SepetOgesi> SepetOgeleri => Set<SepetOgesi>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb); // Identity tablolarının ayarları

        // Kategori silinince kurslar sessizce silinmesin
        mb.Entity<Kurs>().HasOne(k => k.Kategori).WithMany(c => c.Kurslar)
            .HasForeignKey(k => k.KategoriId).OnDelete(DeleteBehavior.Restrict);

        // Kursu olan bir eğitmen silinemez (Restrict). SetNull denenirse SQL Server "çoklu cascade yolu" hatası verir,
        // çünkü kullanıcıdan kayda iki yol oluşur. Kullanıcı silme ekranı bunu önceden kontrol eder.
        mb.Entity<Kurs>().HasOne(k => k.EgitmenKullanici).WithMany()
            .HasForeignKey(k => k.EgitmenId).OnDelete(DeleteBehavior.Restrict);

        // Sepet: kullanıcı ya da kurs silinirse sepet satırı da silinir; aynı kurs sepete iki kez girmez
        mb.Entity<SepetOgesi>().HasOne(s => s.Kullanici).WithMany().HasForeignKey(s => s.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<SepetOgesi>().HasOne(s => s.Kurs).WithMany().HasForeignKey(s => s.KursId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<SepetOgesi>().HasIndex(s => new { s.KullaniciId, s.KursId }).IsUnique();

        // Sipariş: kullanıcı silinirse siparişleri de silinir. Kalem -> Kurs Restrict (satılmış kurs silinirse sipariş geçmişi bozulmasın;
        // panelde kurs silmeden önce kontrol edilir)
        mb.Entity<Siparis>().HasOne(s => s.Kullanici).WithMany().HasForeignKey(s => s.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<SiparisKalemi>().HasOne(i => i.Siparis).WithMany(s => s.Kalemler).HasForeignKey(i => i.SiparisId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<SiparisKalemi>().HasOne(i => i.Kurs).WithMany().HasForeignKey(i => i.KursId).OnDelete(DeleteBehavior.Restrict);

        // Kurs silinirse dersleri ve kayıtları da silinsin
        mb.Entity<Ders>().HasOne(d => d.Kurs).WithMany(k => k.Dersler)
            .HasForeignKey(d => d.KursId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Kayit>().HasOne(k => k.Kurs).WithMany(c => c.Kayitlar)
            .HasForeignKey(k => k.KursId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<Kayit>().HasOne(k => k.Kullanici).WithMany(u => u.Kayitlar)
            .HasForeignKey(k => k.KullaniciId).OnDelete(DeleteBehavior.Cascade);

        // İzleme kaydı: kayıt silinirse izlemeleri de silinir. Ders tarafı Restrict: SQL Server'da çoklu cascade yolu hatası olmasın.
        mb.Entity<DersIzleme>().HasOne(i => i.Kayit).WithMany(k => k.Izlemeler)
            .HasForeignKey(i => i.KayitId).OnDelete(DeleteBehavior.Cascade);
        mb.Entity<DersIzleme>().HasOne(i => i.Ders).WithMany()
            .HasForeignKey(i => i.DersId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<DersIzleme>().HasIndex(i => new { i.KayitId, i.DersId }).IsUnique(); // bir ders bir kez izlenmiş sayılır

        // Aynı öğrenci aynı kursa iki kez yazılamaz (benzersiz indeks)
        mb.Entity<Kayit>().HasIndex(k => new { k.KullaniciId, k.KursId }).IsUnique();
    }
}
