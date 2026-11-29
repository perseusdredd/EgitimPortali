namespace EgitimPortali.Models;

public class Kullanici
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Sifre { get; set; } = ""; // shortcut: düz metin, finalde Identity hash'leyecek
    public string Rol { get; set; } = "Admin";
}
