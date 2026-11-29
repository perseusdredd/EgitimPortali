using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.ViewModels;

// Formda sadece kullanıcıdan alınacak alanlar; Kurs entity'sinden ayrı tutulur.
public class KursViewModel
{
    [Required(ErrorMessage = "Başlık gerekli"), StringLength(100)]
    public string Baslik { get; set; } = "";

    [Required(ErrorMessage = "Açıklama gerekli")]
    public string Aciklama { get; set; } = "";

    [Required(ErrorMessage = "Eğitmen gerekli")]
    public string Egitmen { get; set; } = "";

    [Range(0, 100000, ErrorMessage = "Fiyat 0-100000 arası olmalı")]
    public int Fiyat { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçin")]
    public int KategoriId { get; set; }
}
