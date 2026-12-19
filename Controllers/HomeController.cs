using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Herkese açık ana sayfa (giriş gerekmez): tanıtım alanı, kategoriler ve en popüler kurslar.
public class HomeController : Controller
{
    private readonly KursRepository _kursRepository;
    private readonly KategoriRepository _kategoriRepository;

    public HomeController(KursRepository kursRepository, KategoriRepository kategoriRepository)
    {
        _kursRepository = kursRepository;
        _kategoriRepository = kategoriRepository;
    }

    public IActionResult Index()
    {
        ViewBag.Kategoriler = _kategoriRepository.GetList();
        var kurslar = _kursRepository.GetPopuler(6);
        return View(kurslar);
    }
}
