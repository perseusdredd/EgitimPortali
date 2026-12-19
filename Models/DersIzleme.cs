namespace EgitimPortali.Models;

// Bir öğrencinin (Kayit üzerinden) bir dersin videosunu SONUNA KADAR izlediğinin kaydı.
// Kurslarım'daki tik işareti ve ilerleme yüzdesi bu tablodan hesaplanır.
public class DersIzleme
{
    public int Id { get; set; }
    public int KayitId { get; set; }
    public Kayit? Kayit { get; set; }
    public int DersId { get; set; }
    public Ders? Ders { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
}
