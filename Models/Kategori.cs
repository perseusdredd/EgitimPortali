namespace EgitimPortali.Models;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public List<Kurs> Kurslar { get; set; } = new();
}
