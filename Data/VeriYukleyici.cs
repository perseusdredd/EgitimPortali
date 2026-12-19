using EgitimPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Data;

// Uygulama ilk açıldığında: veritabanını oluşturur/günceller (Migrate), rolleri, hazır kullanıcıları ve DEMO eğitimleri ekler.
// Her şey "yoksa ekle" mantığıyla çalışır; tekrar çalışınca aynı veriyi ikinci kez eklemez.
public static class VeriYukleyici
{
    public static readonly string[] Roller = ["Admin", "Egitmen", "Ogrenci"];

    // Tüm demo derslerde aynı 10 saniyelik örnek video kullanılır (wwwroot/video)
    private const string OrnekVideo = "/video/ornek-ders.webm";

    // Demo kursların fotoğrafları (wwwroot/img/kurslar altında, Unsplash lisanslı)
    private static readonly Dictionary<string, string> Resimler = new()
    {
        ["C# ile Programlamaya Giriş"] = "/img/kurslar/csharp.jpg",
        ["Nesne Tabanlı Programlama"] = "/img/kurslar/oop.jpg",
        ["ASP.NET Core MVC Uygulama Geliştirme"] = "/img/kurslar/aspnet.jpg",
        ["Web Tasarımı: HTML, CSS, Bootstrap"] = "/img/kurslar/web-tasarim.jpg",
        ["JavaScript ve jQuery ile AJAX"] = "/img/kurslar/javascript.jpg",
        ["SQL Server ve Veritabanı Tasarımı"] = "/img/kurslar/sql-server.jpg",
        ["Veritabanı Yönetimine Giriş"] = "/img/kurslar/veritabani.jpg",
        ["İngilizce A1 Temel Seviye"] = "/img/kurslar/ingilizce-a1.jpg",
        ["İş İngilizcesi"] = "/img/kurslar/is-ingilizcesi.jpg",
        ["Arayüz Tasarımı (UI/UX) Temelleri"] = "/img/kurslar/ui-ux.jpg",
        ["Excel ile Veri Analizi"] = "/img/kurslar/excel.jpg",
        ["Etkili Sunum Teknikleri"] = "/img/kurslar/sunum.jpg",
    };

    public static async Task YukleAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        if (db.Database.IsRelational()) await db.Database.MigrateAsync(); else await db.Database.EnsureCreatedAsync();

        var roller = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var kullanicilar = sp.GetRequiredService<UserManager<AppUser>>();

        foreach (var rol in Roller)
            if (!await roller.RoleExistsAsync(rol)) await roller.CreateAsync(new IdentityRole(rol));

        // Hazır hesaplar (demo): admin, eğitmen ve bir öğrenci
        await KullaniciEkle(kullanicilar, "admin@egitim.com", "Yönetici", "Admin123", "Admin", DateTime.Now.AddMonths(-12));
        await KullaniciEkle(kullanicilar, "egitmen@egitim.com", "Ali Veli", "Egitmen123", "Egitmen", DateTime.Now.AddMonths(-11));
        await KullaniciEkle(kullanicilar, "ogrenci@egitim.com", "Demo Öğrenci", "Ogrenci123", "Ogrenci", DateTime.Now.AddMonths(-3));

        // Videosu olmayan derslere örnek videoyu ata (eski veritabanlarını da tamamlar)
        foreach (var d in await db.Dersler.Where(d => d.VideoYolu == null).ToListAsync()) d.VideoYolu = OrnekVideo;

        // Resmi olmayan demo kurslara fotoğraf ata (eski veritabanlarını da tamamlar)
        foreach (var k in await db.Kurslar.Where(k => k.ResimYolu == null).ToListAsync())
            if (Resimler.TryGetValue(k.Baslik, out var yol)) k.ResimYolu = yol;
        await db.SaveChangesAsync();

        // Demo eğitmen hesapları: her demo kursun sahibi olan eğitmen (Ali Veli zaten egitmen@egitim.com)
        var egitmenler = new Dictionary<string, AppUser>();
        egitmenler["Ali Veli"] = (await kullanicilar.FindByEmailAsync("egitmen@egitim.com"))!;
        foreach (var ad in new[] { "Zeynep Kaya", "Elif Şahin", "Mehmet Demir", "Ayşe Yılmaz", "Can Öztürk" })
        {
            var e = await KullaniciEkle(kullanicilar, Sade(ad) + "@ornek.com", ad, "Egitmen123", "Egitmen", DateTime.Now.AddMonths(-10));
            if (e != null) egitmenler[ad] = e;
        }

        // Sahibi olmayan (eski) kursları eğitmen adına göre eşleştir
        foreach (var k in await db.Kurslar.Where(k => k.EgitmenId == null).ToListAsync())
            if (egitmenler.TryGetValue(k.Egitmen, out var sahip)) k.EgitmenId = sahip.Id;
        await db.SaveChangesAsync();

        if (await db.Kurslar.AnyAsync()) return; // demo eğitimler zaten eklenmişse çık

        // ---- Kategoriler ----
        var kat = new Dictionary<string, Kategori>();
        foreach (var ad in new[] { "Yazılım", "Web Geliştirme", "Veritabanı", "Dil", "Tasarım", "Ofis ve Verimlilik" })
        {
            var k = await db.Kategoriler.FirstOrDefaultAsync(c => c.Ad == ad) ?? new Kategori { Ad = ad };
            if (k.Id == 0) db.Kategoriler.Add(k);
            kat[ad] = k;
        }
        await db.SaveChangesAsync();

        // ---- Demo kurslar: (başlık, açıklama, eğitmen, fiyat, süre, seviye, kategori, ders başlıkları) ----
        var kurslar = new (string, string, string, int, int, string, string, string[])[]
        {
            ("C# ile Programlamaya Giriş", "Sıfırdan C#: değişkenler, döngüler, sınıflar ve nesne tabanlı programlamanın temelleri.", "Ali Veli", 250, 24, "Başlangıç", "Yazılım",
                ["Kurulum ve ilk program", "Değişkenler ve veri tipleri", "Koşullar ve döngüler", "Metotlar", "Sınıflar ve nesneler", "Koleksiyonlar ve LINQ"]),
            ("Nesne Tabanlı Programlama", "Kalıtım, çok biçimlilik, arayüzler ve SOLID ilkeleriyle temiz kod yazmayı öğrenin.", "Ali Veli", 320, 18, "Orta", "Yazılım",
                ["Sınıf tasarımı", "Kalıtım", "Çok biçimlilik", "Arayüzler", "SOLID ilkeleri"]),
            ("ASP.NET Core MVC Uygulama Geliştirme", "Controller, View ve Model yapısıyla sıfırdan bir web uygulaması geliştirin.", "Zeynep Kaya", 420, 32, "Orta", "Web Geliştirme",
                ["MVC mimarisi", "Routing ve Controller", "Razor View ve Tag Helper", "Form ve doğrulama", "Identity ile üyelik", "SignalR ile canlı özellikler", "Yayına alma"]),
            ("Web Tasarımı: HTML, CSS, Bootstrap", "Duyarlı (responsive) sayfalar tasarlayın: HTML5, CSS3 ve Bootstrap bileşenleri.", "Elif Şahin", 200, 16, "Başlangıç", "Web Geliştirme",
                ["HTML iskeleti", "CSS ile biçimlendirme", "Flexbox ve Grid", "Bootstrap bileşenleri", "Responsive tasarım"]),
            ("JavaScript ve jQuery ile AJAX", "Sayfa yenilemeden çalışan arayüzler: DOM, olaylar, jQuery ve AJAX istekleri.", "Zeynep Kaya", 280, 20, "Orta", "Web Geliştirme",
                ["JavaScript temelleri", "DOM ve olaylar", "jQuery seçicileri", "AJAX ile veri çekme", "Form gönderimi"]),
            ("SQL Server ve Veritabanı Tasarımı", "Tablo tasarımı, ilişkiler, sorgular ve Entity Framework Code-First yaklaşımı.", "Mehmet Demir", 300, 22, "Orta", "Veritabanı",
                ["İlişkisel model", "SELECT ve JOIN", "Index ve performans", "Entity Framework Code-First", "Migration yönetimi"]),
            ("Veritabanı Yönetimine Giriş", "Veritabanı kavramları, normalizasyon ve temel SQL komutları.", "Mehmet Demir", 180, 12, "Başlangıç", "Veritabanı",
                ["Veritabanı nedir?", "Tablo ve anahtarlar", "Normalizasyon", "Temel SQL"]),
            ("İngilizce A1 Temel Seviye", "Günlük konuşma, temel dilbilgisi ve ilk 500 kelime.", "Ayşe Yılmaz", 150, 30, "Başlangıç", "Dil",
                ["Tanışma ve selamlaşma", "Sayılar ve zaman", "Basit cümle kurma", "Günlük rutinler", "Alışveriş diyalogları"]),
            ("İş İngilizcesi", "E-posta, toplantı ve sunum için kalıplar; profesyonel iletişim becerileri.", "Ayşe Yılmaz", 260, 20, "Orta", "Dil",
                ["İş e-postaları", "Toplantı kalıpları", "Telefon görüşmesi", "Sunum yapma"]),
            ("Arayüz Tasarımı (UI/UX) Temelleri", "Renk, tipografi, hizalama ve kullanılabilirlik ilkeleriyle modern arayüzler.", "Elif Şahin", 340, 14, "Başlangıç", "Tasarım",
                ["Tasarım ilkeleri", "Renk ve tipografi", "Kullanıcı akışları", "Prototip çıkarma", "Tasarım sistemi"]),
            ("Excel ile Veri Analizi", "Formüller, özet tablolar, grafikler ve raporlama ile verimli çalışma.", "Can Öztürk", 190, 12, "Başlangıç", "Ofis ve Verimlilik",
                ["Formül temelleri", "Düşeyara ve İndis-Kaçıncı", "Özet tablolar", "Grafikler", "Raporlama"]),
            ("Etkili Sunum Teknikleri", "Akıcı anlatım, slayt tasarımı ve kitle karşısında özgüven.", "Can Öztürk", 140, 8, "Başlangıç", "Ofis ve Verimlilik",
                ["Hikâye kurgusu", "Slayt tasarımı", "Beden dili", "Soru-cevap yönetimi"]),
        };

        var rnd = new Random(42); // sabit tohum: her kurulumda aynı demo veri çıkar
        var kursListesi = new List<Kurs>();
        foreach (var (baslik, aciklama, egitmen, fiyat, sure, seviye, kategori, dersler) in kurslar)
        {
            var kurs = new Kurs
            {
                Baslik = baslik, Aciklama = aciklama, Egitmen = egitmen, Fiyat = fiyat, SureSaat = sure, Seviye = seviye,
                EgitmenId = egitmenler.TryGetValue(egitmen, out var sahibi) ? sahibi.Id : null,
                KategoriId = kat[kategori].Id, Yayinda = true, OlusturmaTarihi = DateTime.Now.AddDays(-rnd.Next(30, 330))
            };
            for (int i = 0; i < dersler.Length; i++)
                kurs.Dersler.Add(new Ders { Baslik = dersler[i], Sira = i + 1, SureDakika = 15 + rnd.Next(0, 6) * 5, VideoYolu = OrnekVideo });
            kursListesi.Add(kurs);
        }
        kursListesi[^1].Yayinda = false; // bir kurs taslak kalsın (panelde "Taslak" rozeti görünsün)
        foreach (var k in kursListesi) if (Resimler.TryGetValue(k.Baslik, out var yol)) k.ResimYolu = yol;
        db.Kurslar.AddRange(kursListesi);
        await db.SaveChangesAsync();

        // ---- Demo öğrenciler ----
        var adlar = new[] { "Selin Arslan", "Burak Öz", "Deniz Aydın", "Ece Koç", "Mert Yıldız", "Zehra Polat", "Kaan Erdem", "Seda Güneş",
                            "Emre Taş", "Büşra Aksoy", "Onur Kılıç", "Gizem Çelik", "Tolga Şen", "Naz Avcı" };
        var ogrenciler = new List<AppUser>();
        foreach (var ad in adlar)
        {
            var eposta = Sade(ad) + "@ornek.com";
            var u = await KullaniciEkle(kullanicilar, eposta, ad, "Ogrenci123", "Ogrenci", DateTime.Now.AddDays(-rnd.Next(340, 365)));
            if (u != null) ogrenciler.Add(u);
        }
        var demo = await kullanicilar.FindByEmailAsync("ogrenci@egitim.com");
        if (demo != null) ogrenciler.Add(demo);

        // ---- Demo kayıtlar: son 12 aya dağılmış; sonraki aylara doğru artan ağırlık (büyüyen platform grafiği) ----
        var simdi = DateTime.Now;
        var buAyBasi = new DateTime(simdi.Year, simdi.Month, 1);
        // Ay ağırlıkları: 0 = 11 ay önce ... 11 = bu ay (bu ay yarım olduğu için payı günle orantılı)
        var agirlik = Enumerable.Range(0, 12)
            .Select(i => (i + 1.5) * (i == 11 ? Math.Min(1.0, simdi.Day / (double)DateTime.DaysInMonth(simdi.Year, simdi.Month)) * 1.4 : 1.0)).ToArray();
        DateTime TarihSec()
        {
            double x = rnd.NextDouble() * agirlik.Sum(); int ay = 0;
            while (ay < 11 && x > agirlik[ay]) { x -= agirlik[ay]; ay++; }
            var basi = buAyBasi.AddMonths(ay - 11);
            int gun = ay == 11 ? simdi.Day : DateTime.DaysInMonth(basi.Year, basi.Month);
            var t = basi.AddDays(rnd.Next(0, gun)).AddHours(rnd.Next(8, 22)).AddMinutes(rnd.Next(0, 60));
            return t > simdi ? simdi.AddMinutes(-rnd.Next(5, 600)) : t;
        }

        var yayindakiler = kursListesi.Where(k => k.Yayinda).ToList();
        foreach (var og in ogrenciler)
        {
            int kacKurs = 2 + rnd.Next(0, 4);
            foreach (var kurs in yayindakiler.OrderBy(_ => rnd.Next()).Take(kacKurs))
            {
                var tarih = TarihSec();
                // eski kayıt daha çok ilerlemiş olur
                int ilerleme = Math.Clamp((int)((simdi - tarih).TotalDays / 365 * 100 * (0.6 + rnd.NextDouble())) + rnd.Next(0, 15), 0, 100);
                // İlerleme artık izlenen ders sayısından gelir: yüzdeye karşılık gelen kadar ilk ders "izlendi" yapılır
                var siraliDersler = kurs.Dersler.OrderBy(d => d.Sira).ToList();
                int izlenen = Math.Min(siraliDersler.Count, (int)Math.Round(ilerleme / 100.0 * siraliDersler.Count));
                var kayit = new Kayit { KullaniciId = og.Id, KursId = kurs.Id, Tarih = tarih, Ilerleme = siraliDersler.Count == 0 ? 0 : izlenen * 100 / siraliDersler.Count };
                for (int i = 0; i < izlenen; i++)
                    kayit.Izlemeler.Add(new DersIzleme { DersId = siraliDersler[i].Id, Tarih = tarih.AddDays(i + 1) > simdi ? simdi : tarih.AddDays(i + 1) });
                db.Kayitlar.Add(kayit);
                // Her demo kayıt için ödenmiş bir sipariş (gelir rakamları ve sipariş listesi dolu görünsün)
                db.Siparisler.Add(new Siparis
                {
                    KullaniciId = og.Id, Tarih = tarih, Durum = "Ödendi", Toplam = kurs.Fiyat,
                    Kalemler = { new SiparisKalemi { KursId = kurs.Id, Fiyat = kurs.Fiyat } }
                });
            }
        }
        await db.SaveChangesAsync();
    }

    // Kullanıcı yoksa oluşturur, rolünü verir. Varsa mevcut olanı döndürür.
    private static async Task<AppUser?> KullaniciEkle(UserManager<AppUser> um, string eposta, string adSoyad, string sifre, string rol, DateTime kayitTarihi)
    {
        var u = await um.FindByEmailAsync(eposta);
        if (u != null) return u;
        u = new AppUser { UserName = eposta, Email = eposta, EmailConfirmed = true, AdSoyad = adSoyad, KayitTarihi = kayitTarihi };
        var sonuc = await um.CreateAsync(u, sifre);
        if (!sonuc.Succeeded) return null;
        await um.AddToRoleAsync(u, rol);
        return u;
    }

    // "Selin Arslan" -> "selin.arslan" (e-posta için; Türkçe harfler sadeleşir)
    private static string Sade(string ad) =>
        ad.ToLowerInvariant().Replace('ı', 'i').Replace('ş', 's').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o').Replace('ç', 'c').Replace(' ', '.');
}
