using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// CONTROLLER: tarayıcıdan gelen isteği karşılar, veriyi alır, bir View'a gönderir.
// Bu controller ASP.NET Identity ile üye olma, giriş ve çıkış işlerini yapar.
public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;     // kullanıcı oluşturma / rol verme
    private readonly SignInManager<AppUser> _signInManager; // giriş / çıkış (cookie işlerini yapar)

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET /Account/Login -> boş giriş formunu gösterir
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST /Account/Login -> form gönderilince çalışır
    [HttpPost]
    public async Task<IActionResult> Login(GirisViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        // ViewModel'deki [Required] kurallarına uyulmadıysa formu hatalarla geri göster
        if (!ModelState.IsValid) return View(model);

        var kullanici = await _userManager.FindByEmailAsync(model.Email);
        if (kullanici == null)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı!");
            return View(model);
        }

        // PasswordSignInAsync: şifreyi hash ile karşılaştırır, doğruysa cookie verir. 5 yanlış denemede hesap kısa süre kilitlenir.
        var sonuc = await _signInManager.PasswordSignInAsync(kullanici, model.Sifre, model.BeniHatirla, lockoutOnFailure: true);
        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError("", "Çok fazla hatalı deneme. Birkaç dakika sonra tekrar deneyin.");
            return View(model);
        }
        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı!");
            return View(model);
        }

        // Gidilmek istenen adres varsa (ve bu sitenin içindeyse) oraya, yoksa role göre ilgili sayfaya
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        if (await _userManager.IsInRoleAsync(kullanici, "Admin") || await _userManager.IsInRoleAsync(kullanici, "Egitmen"))
            return RedirectToAction("Index", "Panel");
        return RedirectToAction("Kurslarim", "Kurslar");
    }

    // GET /Account/Register -> üyelik formu
    public IActionResult Register()
    {
        return View();
    }

    // POST /Account/Register -> yeni üye oluşturur, "Ogrenci" rolü verir ve giriş yaptırır
    [HttpPost]
    public async Task<IActionResult> Register(KayitOlViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var kullanici = new AppUser { UserName = model.Email, Email = model.Email, AdSoyad = model.AdSoyad, EmailConfirmed = true };
        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre); // şifre hash'lenerek kaydedilir
        if (!sonuc.Succeeded)
        {
            // Identity'nin hataları (şifre çok kısa, e-posta kayıtlı vb.) forma eklenir
            foreach (var hata in sonuc.Errors) ModelState.AddModelError("", HataMetni(hata));
            return View(model);
        }

        await _userManager.AddToRoleAsync(kullanici, "Ogrenci"); // herkes önce öğrenci olur; yönetici rol sayfasından yükseltir
        await _signInManager.SignInAsync(kullanici, isPersistent: false);
        return RedirectToAction("Index", "Kurslar");
    }

    // Çıkış: cookie silinir, oturum biter
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // Yetkisi olmayan sayfaya girmeye çalışan kullanıcı buraya yönlenir
    public IActionResult ErisimEngellendi()
    {
        return View();
    }

    // Identity hata kodlarını Türkçeye çevirir
    private static string HataMetni(IdentityError e) => e.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Bu e-posta ile zaten bir hesap var!",
        "PasswordTooShort" => "Şifre en az 6 karakter olmalı!",
        "PasswordRequiresDigit" => "Şifre en az bir rakam içermeli!",
        "PasswordRequiresLower" => "Şifre en az bir küçük harf içermeli!",
        "PasswordRequiresUpper" => "Şifre en az bir büyük harf içermeli!",
        _ => e.Description
    };
}
