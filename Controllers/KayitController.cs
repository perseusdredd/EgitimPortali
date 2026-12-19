using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Yönetim panelinde kurs kayıtlarının (öğrenci-kurs) listesi ve silinmesi. Sayfa SignalR ile canlı güncellenir.
[Authorize(Roles = "Admin,Egitmen")]
public class KayitController : Controller
{
    private readonly KayitRepository _kayitRepository;

    public KayitController(KayitRepository kayitRepository)
    {
        _kayitRepository = kayitRepository;
    }

    public IActionResult Index()
    {
        return View(_kayitRepository.GetList());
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
