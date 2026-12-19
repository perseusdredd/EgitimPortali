namespace EgitimPortali.Models;

// SİPARİŞ: sepet onaylanınca oluşur. Bu projede ödeme ÖRNEKTİR: onaylanınca doğrudan "Ödendi" olur (kart bilgisi alınmaz).
public class Siparis
{
    public int Id { get; set; }
    public string KullaniciId { get; set; } = "";
    public AppUser? Kullanici { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public int Toplam { get; set; }                 // kalemlerin fiyat toplamı (₺)
    public string Durum { get; set; } = "Ödendi";   // örnek ödeme: her zaman Ödendi
    public List<SiparisKalemi> Kalemler { get; set; } = new();
}

// Siparişteki her kurs satırı. Fiyat, sipariş anındaki fiyatın kopyasıdır (kurs fiyatı sonra değişse bile sipariş değişmez).
public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public Siparis? Siparis { get; set; }
    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
    public int Fiyat { get; set; }
}
