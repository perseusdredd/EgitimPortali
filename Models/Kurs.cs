namespace EgitimPortali.Models;

public class Kurs
{
    public int Id { get; set; }
    public string Baslik { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string Egitmen { get; set; } = "";
    public int Fiyat { get; set; } // shortcut: kuruş yok, finalde decimal'e geçilebilir
    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }
}
