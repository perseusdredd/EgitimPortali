namespace EgitimPortali.Models;

// Bir kursun içindeki tek bir ders (video/konu başlığı).
public class Ders
{
    public int Id { get; set; }
    public string Baslik { get; set; } = "";
    public int SureDakika { get; set; }
    public int Sira { get; set; }            // kurstaki sıra numarası
    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
}
