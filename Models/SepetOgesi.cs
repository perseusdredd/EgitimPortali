namespace EgitimPortali.Models;

// SEPET: öğrencinin "sepete ekle" dediği ama henüz onaylamadığı kurslar (her satır bir kurs).
public class SepetOgesi
{
    public int Id { get; set; }
    public string KullaniciId { get; set; } = "";
    public AppUser? Kullanici { get; set; }
    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
}
