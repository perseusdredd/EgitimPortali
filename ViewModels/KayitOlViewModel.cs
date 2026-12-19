using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// Üye olma (kayıt) formundaki alanlar
public class KayitOlViewModel
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad Soyad Giriniz!")]
    [StringLength(80, ErrorMessage = "Ad Soyad en fazla 80 karakter olabilir!")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta Giriniz!")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
    public string Email { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre Giriniz!")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Şifre (tekrar)")]
    [DataType(DataType.Password)]
    [Compare("Sifre", ErrorMessage = "Şifreler aynı değil!")]
    public string SifreTekrar { get; set; } = "";
}
