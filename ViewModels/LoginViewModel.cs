using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// Giriş formundaki alanlar
public class LoginViewModel
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta Giriniz!")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
    public string Email { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre Giriniz!")]
    public string Sifre { get; set; } = "";
}
