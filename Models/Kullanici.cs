namespace EgitimPortali.Models;

// Giriş yapabilen kullanıcı. Rol alanı "Admin" ise yönetim paneline girebilir.
public class Kullanici
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Sifre { get; set; } = ""; 
    public string Rol { get; set; } = "Admin";
}
