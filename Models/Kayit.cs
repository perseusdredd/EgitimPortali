namespace EgitimPortali.Models;

// KAYIT = bir öğrencinin bir kursa yazılması (öğrenci <-> kurs çoka-çok ilişkisini bu ara tablo kurar).
public class Kayit
{
    public int Id { get; set; }
    public string KullaniciId { get; set; } = ""; // AspNetUsers.Id (string)
    public AppUser? Kullanici { get; set; }
    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public int Ilerleme { get; set; }             // 0-100 arası tamamlanma yüzdesi (izlenen ders sayısından otomatik hesaplanır)
    public List<DersIzleme> Izlemeler { get; set; } = new(); // sonuna kadar izlenen dersler
}
