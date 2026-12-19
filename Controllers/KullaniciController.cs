using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers;

// Üye listesi ve ROL ATAMA sayfası. Sadece Admin girebilir.
[Authorize(Roles = "Admin")]
public class KullaniciController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly EgitimPortali.Data.AppDbContext _db;

    public KullaniciController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, EgitimPortali.Data.AppDbContext db)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // Tüm üyeler ve rolleri
    public async Task<IActionResult> Index()
    {
        var liste = new List<KullaniciSatir>();
        foreach (var u in await _userManager.Users.Include(u => u.Kayitlar).OrderBy(u => u.AdSoyad).ToListAsync())
            liste.Add(new KullaniciSatir { Kullanici = u, Roller = await _userManager.GetRolesAsync(u), KayitSayisi = u.Kayitlar.Count });
        return View(liste);
    }

    // GET /Kullanici/Update/abc: bir üyenin rollerini düzenleme formu (onay kutuları)
    public async Task<IActionResult> Update(string id)
    {
        var u = await _userManager.FindByIdAsync(id);
        if (u == null) return NotFound();
        return View(await FormHazirla(u));
    }

    // POST: seçilen rolleri kaydeder (seçilmeyenler kaldırılır)
    [HttpPost]
    public async Task<IActionResult> Update(string id, string[] roller)
    {
        var u = await _userManager.FindByIdAsync(id);
        if (u == null) return NotFound();

        // Güvenlik: yönetici kendi Admin rolünü kaldırıp panelin dışında kalmasın
        if (u.Id == _userManager.GetUserId(User) && !roller.Contains("Admin"))
        {
            TempData["Hata"] = "Kendi Admin rolünüzü kaldıramazsınız.";
            return RedirectToAction("Update", new { id });
        }

        var mevcut = await _userManager.GetRolesAsync(u);
        await _userManager.RemoveFromRolesAsync(u, mevcut.Except(roller));
        await _userManager.AddToRolesAsync(u, roller.Except(mevcut));
        TempData["Basari"] = $"{u.AdSoyad} kullanıcısının rolleri güncellendi.";
        return RedirectToAction("Index");
    }

    // AJAX ile üye silme (kendini silemez)
    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var u = await _userManager.FindByIdAsync(id);
        if (u == null) return NotFound();
        if (u.Id == _userManager.GetUserId(User)) return BadRequest("Kendinizi silemezsiniz.");
        if (_db.Kurslar.Any(k => k.EgitmenId == id)) return BadRequest("Bu kullanıcının kursları var. Önce kurslarının eğitmenini değiştirin.");
        await _userManager.DeleteAsync(u);
        return Ok();
    }

    private async Task<KullaniciRolViewModel> FormHazirla(AppUser u)
    {
        var sahip = await _userManager.GetRolesAsync(u);
        return new KullaniciRolViewModel
        {
            Id = u.Id, AdSoyad = u.AdSoyad, Email = u.Email ?? "",
            Roller = _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToList(),
            SecilenRoller = sahip.ToList()
        };
    }
}
