using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Yönetim paneli ana sayfası (özet): rakamlar, grafik, son kayıtlar. Admin ve Eğitmen girebilir.
[Authorize(Roles = "Admin,Egitmen")]
public class PanelController : Controller
{
    private readonly IstatistikRepository _istatistikRepository;
    private readonly UserManager<AppUser> _userManager;

    public PanelController(IstatistikRepository istatistikRepository, UserManager<AppUser> userManager)
    {
        _istatistikRepository = istatistikRepository;
        _userManager = userManager;
    }

    // Eğitmen kendi kurslarının rakamlarını, Admin tüm platformu görür
    public IActionResult Index()
    {
        return View(_istatistikRepository.GetPanel(KursYetki.EgitmenFiltresi(User, _userManager.GetUserId(User))));
    }
}
