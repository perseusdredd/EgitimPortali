using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EgitimPortali.Controllers;

// Yönetim panelindeki kurs işlemleri (liste, ekle, düzenle, sil).
// Admin tüm kursları yönetir. Eğitmen YALNIZCA KENDİ kurslarını görür ve düzenler (KursYetki sınıfı bu kuralı uygular).
[Authorize(Roles = "Admin,Egitmen")]
public class KursController : Controller
{
    private readonly KursRepository _kursRepository;
    private readonly KategoriRepository _kategoriRepository;
    private readonly UserManager<AppUser> _userManager;

    public KursController(KursRepository kursRepository, KategoriRepository kategoriRepository, UserManager<AppUser> userManager)
    {
        _kursRepository = kursRepository;
        _kategoriRepository = kategoriRepository;
        _userManager = userManager;
    }

    // Kurs listesi (eğitmen sadece kendi kurslarını görür)
    public IActionResult Index()
    {
        var kurslar = _kursRepository.GetList(KursYetki.EgitmenFiltresi(User, _userManager.GetUserId(User)));
        return View(kurslar);
    }

    // GET: boş ekleme formu
    public async Task<IActionResult> Add()
    {
        await FormListeleriniDoldur();
        return View(new KursViewModel());
    }

    // POST: form gönderilince kursu kaydeder
    [HttpPost]
    public async Task<IActionResult> Add(KursViewModel model)
    {
        if (!ModelState.IsValid) // doğrulama hatası varsa formu geri göster
        {
            await FormListeleriniDoldur();
            return View(model);
        }
        var kurs = new Kurs();
        await Eslestir(kurs, model, yeniKurs: true);
        _kursRepository.Add(kurs);
        TempData["Basari"] = "Kurs eklendi. Şimdi derslerini (videolarını) ekleyebilirsiniz.";
        return RedirectToAction("Index", "Ders", new { kursId = kurs.Id });
    }

    // GET /Kurs/Update/3: mevcut kursun bilgileriyle dolu form
    public async Task<IActionResult> Update(int id)
    {
        var kurs = _kursRepository.GetById(id);
        if (kurs == null) return NotFound(); // böyle bir kurs yoksa 404
        if (!KursYetki.Duzenleyebilir(User, _userManager.GetUserId(User), kurs)) return Forbid(); // başkasının kursu: erişim yok

        await FormListeleriniDoldur();
        return View(new KursViewModel
        {
            Baslik = kurs.Baslik, Aciklama = kurs.Aciklama, EgitmenId = kurs.EgitmenId, Fiyat = kurs.Fiyat,
            SureSaat = kurs.SureSaat, Seviye = kurs.Seviye, ResimYolu = kurs.ResimYolu, Yayinda = kurs.Yayinda, KategoriId = kurs.KategoriId
        });
    }

    // POST /Kurs/Update/3: değişiklikleri kaydeder
    [HttpPost]
    public async Task<IActionResult> Update(int id, KursViewModel model)
    {
        var kurs = _kursRepository.GetById(id);
        if (kurs == null) return NotFound();
        if (!KursYetki.Duzenleyebilir(User, _userManager.GetUserId(User), kurs)) return Forbid();

        if (!ModelState.IsValid)
        {
            await FormListeleriniDoldur();
            return View(model);
        }
        await Eslestir(kurs, model, yeniKurs: false);
        _kursRepository.Update(kurs);
        TempData["Basari"] = "Kurs güncellendi.";
        return RedirectToAction("Index");
    }

    // AJAX ile çağrılır (Views/Kurs/Index.cshtml içindeki $.post). Sadece Admin siler. Satılmış kurs silinmez (sipariş geçmişi bozulmasın).
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        if (_kursRepository.SatilmisMi(id))
            return BadRequest("Bu kurs satıldığı için silinemez. Bunun yerine düzenleyip 'Yayında' seçeneğini kapatın.");
        _kursRepository.Delete(id);
        return Ok();
    }

    // Formdaki açılır listeleri doldurur
    private async Task FormListeleriniDoldur()
    {
        ViewBag.Kategoriler = new SelectList(_kategoriRepository.GetList(), "Id", "Ad");
        ViewBag.Seviyeler = new SelectList(new[] { "Başlangıç", "Orta", "İleri" });
        ViewBag.SahipAd = (await _userManager.GetUserAsync(User))?.AdSoyad;
        if (User.IsInRole("Admin"))
        {
            // Admin kursun sahibini (eğitmenini) listeden seçer
            var egitmenler = (await _userManager.GetUsersInRoleAsync("Egitmen")).Concat(await _userManager.GetUsersInRoleAsync("Admin"))
                .DistinctBy(u => u.Id).OrderBy(u => u.AdSoyad).ToList();
            ViewBag.Egitmenler = new SelectList(egitmenler, "Id", "AdSoyad");
        }
    }

    // ViewModel'deki değerleri Kurs'a kopyalar; kursun sahibini (eğitmen) belirler
    private async Task Eslestir(Kurs kurs, KursViewModel model, bool yeniKurs)
    {
        kurs.Baslik = model.Baslik;
        kurs.Aciklama = model.Aciklama;
        kurs.Fiyat = model.Fiyat;
        kurs.SureSaat = model.SureSaat;
        kurs.Seviye = model.Seviye;
        kurs.ResimYolu = string.IsNullOrWhiteSpace(model.ResimYolu) ? null : model.ResimYolu.Trim();
        kurs.Yayinda = model.Yayinda;
        kurs.KategoriId = model.KategoriId;

        AppUser? sahip = null;
        if (User.IsInRole("Admin") && !string.IsNullOrEmpty(model.EgitmenId))
            sahip = await _userManager.FindByIdAsync(model.EgitmenId);            // admin seçtiği eğitmeni atar
        else if (yeniKurs)
            sahip = await _userManager.GetUserAsync(User);                         // eğitmen kendi kursunu ekler: sahibi kendisi
        if (sahip != null) { kurs.EgitmenId = sahip.Id; kurs.Egitmen = sahip.AdSoyad; }
    }
}
