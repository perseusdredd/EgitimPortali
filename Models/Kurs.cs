namespace EgitimPortali.Models;

// MODEL (entity): veritabanındaki "Kurslar" tablosunun C# karşılığı. Her property bir sütun olur.
public class Kurs
{
    public int Id { get; set; } // "Id" adı otomatik birincil anahtar (primary key) olur
    public string Baslik { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string Egitmen { get; set; } = "";            // eğitmenin görünen adı
    public string? EgitmenId { get; set; }                 // kursun SAHİBİ (AspNetUsers.Id): eğitmen sadece kendi kurslarını düzenleyebilir
    public AppUser? EgitmenKullanici { get; set; }
    public int Fiyat { get; set; }
    public int SureSaat { get; set; } = 10;          // toplam süre (saat)
    public string Seviye { get; set; } = "Başlangıç"; // Başlangıç / Orta / İleri
    public string? ResimYolu { get; set; }           // kurs fotoğrafı (örn. /img/kurslar/csharp.jpg); boşsa desenli kapak gösterilir
    public bool Yayinda { get; set; } = true;        // false ise kullanıcılar göremez
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public int KategoriId { get; set; }      // yabancı anahtar (foreign key): kursun hangi kategoriye ait olduğu
    public Kategori? Kategori { get; set; }  // navigation property: kursun kategorisine doğrudan erişim (k.Kategori.Ad)

    public List<Ders> Dersler { get; set; } = new();   // kursun dersleri (bire-çok)
    public List<Kayit> Kayitlar { get; set; } = new(); // kursa kayıtlı öğrenciler (bire-çok)
}
