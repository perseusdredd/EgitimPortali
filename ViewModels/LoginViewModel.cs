using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta gerekli"), EmailAddress]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli")]
    public string Sifre { get; set; } = "";
}
