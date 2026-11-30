using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Kategori listesi, ekleme ve silme. Sadece Admin girebilir.
[Authorize(Roles = "Admin")]
public class KategoriController : Controller
{
    private readonly KategoriRepository _kategoriRepository;
    private readonly KursRepository _kursRepository;

    public KategoriController(KategoriRepository kategoriRepository, KursRepository kursRepository)
    {
        _kategoriRepository = kategoriRepository;
        _kursRepository = kursRepository;
    }

    public IActionResult Index()
    {
        var kategoriler = _kategoriRepository.GetList();
        return View(kategoriler);
    }

    [HttpPost]
    public IActionResult Add(string ad)
    {
        // TempData: bir sonraki sayfaya tek seferlik mesaj taşır (hata kutusu için)
        if (string.IsNullOrWhiteSpace(ad))
        {
            TempData["Hata"] = "Kategori adı boş olamaz!";
        }
        else
        {
            _kategoriRepository.Add(new Kategori { Ad = ad.Trim() });
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        // Kategoride kurs varsa silmeyi reddet, yoksa kurslar boşta kalır
        if (_kursRepository.KategoridaKursVarMi(id))
        {
            TempData["Hata"] = "Bu kategoride kurs var, silinemez!";
        }
        else
        {
            _kategoriRepository.Delete(id);
        }
        return RedirectToAction("Index");
    }
}
