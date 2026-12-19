using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// Ders ekleme/düzenleme formu (video dosyası ayrıca IFormFile olarak alınır)
public class DersViewModel
{
    [Display(Name = "Ders başlığı")]
    [Required(ErrorMessage = "Başlık Giriniz!")]
    [StringLength(120, ErrorMessage = "Başlık en fazla 120 karakter olabilir!")]
    public string Baslik { get; set; } = "";

    [Display(Name = "Süre (dakika)")]
    [Range(1, 600, ErrorMessage = "Süre 1-600 dakika arası olmalı!")]
    public int SureDakika { get; set; } = 10;

    [Display(Name = "Sıra")]
    [Range(1, 999, ErrorMessage = "Sıra 1-999 arası olmalı!")]
    public int Sira { get; set; } = 1;
}
