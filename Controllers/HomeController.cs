using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Herkese açık ana sayfa (giriş gerekmez): kursları kartlar halinde gösterir.
public class HomeController : Controller
{
    private readonly KursRepository _kursRepository;

    public HomeController(KursRepository kursRepository)
    {
        _kursRepository = kursRepository;
    }

    public IActionResult Index()
    {
        var kurslar = _kursRepository.GetList();
        return View(kurslar);
    }
}
