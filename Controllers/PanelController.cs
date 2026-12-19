using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Yönetim paneli ana sayfası (özet): rakamlar, grafik, son kayıtlar. Admin ve Eğitmen girebilir.
[Authorize(Roles = "Admin,Egitmen")]
public class PanelController : Controller
{
    private readonly IstatistikRepository _istatistikRepository;

    public PanelController(IstatistikRepository istatistikRepository)
    {
        _istatistikRepository = istatistikRepository;
    }

    public IActionResult Index()
    {
        return View(_istatistikRepository.GetPanel());
    }
}
