namespace EgitimPortali.Models;

// Bir kursun içindeki tek bir ders (video/konu başlığı).
public class Ders
{
    public int Id { get; set; }
    public string Baslik { get; set; } = "";
    public int SureDakika { get; set; }
    public int Sira { get; set; }            // kurstaki sıra numarası
    public string? VideoYolu { get; set; }   // ders videosu (demoda hepsi aynı 10 sn'lik örnek video)
    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
}
