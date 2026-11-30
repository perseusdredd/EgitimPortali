namespace EgitimPortali.Models;

// Bir kategorinin birçok kursu olabilir (bire-çok ilişki).
public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public List<Kurs> Kurslar { get; set; } = new(); // bu kategorideki kurslar
}
