using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Yönetim panelinde siparişler: Admin hepsini, Eğitmen yalnızca kendi kurslarının satışlarını görür.
[Authorize(Roles = "Admin,Egitmen")]
public class SiparisController : Controller
{
    private readonly SiparisRepository _siparisRepository;
    private readonly UserManager<AppUser> _userManager;

    public SiparisController(SiparisRepository siparisRepository, UserManager<AppUser> userManager)
    {
        _siparisRepository = siparisRepository;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var egitmenId = KursYetki.EgitmenFiltresi(User, _userManager.GetUserId(User));
        ViewBag.EgitmenId = egitmenId;
        return View(_siparisRepository.GetList(egitmenId));
    }
}
