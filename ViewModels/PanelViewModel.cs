using EgitimPortali.Models;

namespace EgitimPortali.ViewModels;

// Yönetim paneli ana sayfasında gösterilen rakamlar ve listeler
public class PanelViewModel
{
    public int ToplamKurs { get; set; }
    public int YayindakiKurs { get; set; }
    public int ToplamOgrenci { get; set; }
    public int ToplamKayit { get; set; }
    public int BuAyKayit { get; set; }
    public int GecenAyKayit { get; set; }
    public int OrtIlerleme { get; set; } // tüm kayıtların ortalama tamamlanma yüzdesi
    public int ToplamGelir { get; set; } // ödenmiş siparişlerin toplamı (₺)
    public int BuAyGelir { get; set; }
    public bool EgitmenGorunumu { get; set; } // true ise rakamlar sadece giriş yapan eğitmenin kurslarına aittir

    public List<AylikKayit> AylikKayit { get; set; } = new();
    public List<KategoriDagilim> KategoriDagilim { get; set; } = new();
    public List<Kurs> PopulerKurslar { get; set; } = new();
    public List<Kayit> SonKayitlar { get; set; } = new();

    // Bu ay geçen aya göre yüzde kaç değişti (grafik altındaki rozet için)
    public int KayitDegisimYuzde => GecenAyKayit == 0 ? 100 : (int)Math.Round((BuAyKayit - GecenAyKayit) * 100.0 / GecenAyKayit);
}

public class AylikKayit
{
    public string Etiket { get; set; } = "";
    public int Adet { get; set; }
}

public class KategoriDagilim
{
    public string Ad { get; set; } = "";
    public int KursSayisi { get; set; }
    public int KayitSayisi { get; set; }
}
