using System.Security.Claims;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// CONTROLLER: tarayıcıdan gelen isteği karşılar, repository'den veriyi alır, bir View'a gönderir.
// Bu controller giriş / çıkış işini yapar.
public class AccountController : Controller
{
    private readonly KullaniciRepository _kullaniciRepository;

    public AccountController(KullaniciRepository kullaniciRepository)
    {
        _kullaniciRepository = kullaniciRepository;
    }

    // GET /Account/Login -> boş giriş formunu gösterir
    public IActionResult Login()
    {
        return View();
    }

    // POST /Account/Login -> form gönderilince çalışır
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        // ViewModel'deki [Required] kurallarına uyulmadıysa formu hatalarla geri göster
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // E-posta ve şifresi eşleşen kullanıcıyı ara
        var kullanici = _kullaniciRepository.Login(model.Email, model.Sifre);
        if (kullanici == null)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı!");
            return View(model);
        }

        // Claim = kullanıcı hakkında bilgi parçası. İsim ve ROL cookie'ye yazılır; [Authorize(Roles="Admin")] bu role bakar.
        var kimlik = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, kullanici.Email), new Claim(ClaimTypes.Role, kullanici.Rol)], "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(kimlik));
        return RedirectToAction("Index", "Kurs");
    }

    // Çıkış: cookie silinir, oturum biter
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }
}
