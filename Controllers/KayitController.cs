using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Yönetim panelinde kurs kayıtlarının (öğrenci-kurs) listesi ve silinmesi. Sayfa SignalR ile canlı güncellenir.
[Authorize(Roles = "Admin,Egitmen")]
public class KayitController : Controller
{
    private readonly KayitRepository _kayitRepository;
    private readonly UserManager<AppUser> _userManager;

    public KayitController(KayitRepository kayitRepository, UserManager<AppUser> userManager)
    {
        _kayitRepository = kayitRepository;
        _userManager = userManager;
    }

    // Eğitmen sadece kendi kurslarının kayıtlarını görür
    public IActionResult Index()
    {
        return View(_kayitRepository.GetList(KursYetki.EgitmenFiltresi(User, _userManager.GetUserId(User))));
    }

    // AJAX ile çağrılır
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _kayitRepository.Delete(id);
        return Ok();
    }
}
