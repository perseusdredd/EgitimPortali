namespace EgitimPortali.Models;

// MODEL (entity): veritabanındaki "Kurslar" tablosunun C# karşılığı. Her property bir sütun olur.
public class Kurs
{
    public int Id { get; set; } // "Id" adı otomatik birincil anahtar (primary key) olur
    public string Baslik { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string Egitmen { get; set; } = "";
    public int Fiyat { get; set; } 
    public int KategoriId { get; set; }      // yabancı anahtar (foreign key): kursun hangi kategoriye ait olduğu
    public Kategori? Kategori { get; set; }  // navigation property: kursun kategorisine doğrudan erişim (k.Kategori.Ad)
}
