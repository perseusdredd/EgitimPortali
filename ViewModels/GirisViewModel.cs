using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// Giriş formundaki alanlar
public class GirisViewModel
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta Giriniz!")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
    public string Email { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre Giriniz!")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }
}
