using EgitimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// ROL YÖNETİMİ: rolleri listeler, yeni rol ekler, kullanılmayan rolü siler. Sadece Admin girebilir.
[Authorize(Roles = "Admin")]
public class RolController : Controller
{
    private static readonly string[] Korunan = ["Admin", "Egitmen", "Ogrenci"]; // sistemin kullandığı roller silinemez
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;

    public RolController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var satirlar = new List<(string Ad, int Adet, bool Korunan)>();
        foreach (var r in _roleManager.Roles.OrderBy(r => r.Name).ToList())
            satirlar.Add((r.Name!, (await _userManager.GetUsersInRoleAsync(r.Name!)).Count, Korunan.Contains(r.Name)));
        return View(satirlar);
    }

    [HttpPost]
    public async Task<IActionResult> Add(string ad)
    {
        ad = (ad ?? "").Trim();
        if (ad.Length == 0) TempData["Hata"] = "Rol adı boş olamaz!";
        else if (await _roleManager.RoleExistsAsync(ad)) TempData["Hata"] = "Bu rol zaten var!";
        else
        {
            await _roleManager.CreateAsync(new IdentityRole(ad));
            TempData["Basari"] = $"\"{ad}\" rolü eklendi.";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(string ad)
    {
        var rol = await _roleManager.FindByNameAsync(ad);
        if (rol == null) return RedirectToAction("Index");
        if (Korunan.Contains(ad)) TempData["Hata"] = "Sistem rolleri silinemez.";
        else if ((await _userManager.GetUsersInRoleAsync(ad)).Count > 0) TempData["Hata"] = "Bu role atanmış kullanıcılar var, silinemez.";
        else
        {
            await _roleManager.DeleteAsync(rol);
            TempData["Basari"] = $"\"{ad}\" rolü silindi.";
        }
        return RedirectToAction("Index");
    }
}
