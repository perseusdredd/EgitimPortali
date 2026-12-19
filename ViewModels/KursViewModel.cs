using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// VIEWMODEL: formda kullanıcıdan alınacak alanlar. Veritabanı modelinden (Kurs) ayrı tutulur.
// [Display] = formdaki etiket yazısı, [Required] / [Range] = doğrulama kuralları ve hata mesajları.
public class KursViewModel
{
    [Display(Name = "Başlık")]
    [Required(ErrorMessage = "Başlık Giriniz!")]
    [StringLength(100, ErrorMessage = "Başlık en fazla 100 karakter olabilir!")]
    public string Baslik { get; set; } = "";

    [Display(Name = "Açıklama")]
    [Required(ErrorMessage = "Açıklama Giriniz!")]
    public string Aciklama { get; set; } = "";

    [Display(Name = "Eğitmen")]
    public string? EgitmenId { get; set; } // sadece Admin seçer; Eğitmen kendi adına ekler

    [Display(Name = "Fiyat (₺)")]
    [Range(0, 100000, ErrorMessage = "Fiyat 0-100000 arası olmalı!")]
    public int Fiyat { get; set; }

    [Display(Name = "Süre (saat)")]
    [Range(1, 500, ErrorMessage = "Süre 1-500 saat arası olmalı!")]
    public int SureSaat { get; set; } = 10;

    [Display(Name = "Seviye")]
    [Required(ErrorMessage = "Seviye Seçiniz!")]
    public string Seviye { get; set; } = "Başlangıç";

    [Display(Name = "Fotoğraf yolu")]
    [StringLength(300, ErrorMessage = "Yol en fazla 300 karakter olabilir!")]
    public string? ResimYolu { get; set; }

    [Display(Name = "Yayında")]
    public bool Yayinda { get; set; } = true;

    [Display(Name = "Kategori")]
    [Range(1, int.MaxValue, ErrorMessage = "Kategori Seçiniz!")]
    public int KategoriId { get; set; }
}
