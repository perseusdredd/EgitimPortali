using System.Security.Claims;
using EgitimPortali.Data;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

public class AccountController(IRepository<Kullanici> kullanicilar) : Controller
{
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel m)
    {
        if (!ModelState.IsValid) return View(m);

        var k = kullanicilar.GetAll().FirstOrDefault(x => x.Email == m.Email && x.Sifre == m.Sifre);
        if (k == null)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı");
            return View(m);
        }

        // Cookie'ye kullanıcının adı ve rolü yazılır
        var kimlik = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, k.Email), new Claim(ClaimTypes.Role, k.Rol)], "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(kimlik));
        return RedirectToAction("Index", "Kurs");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("Cookies");
        return RedirectToAction("Index", "Home");
    }
}
