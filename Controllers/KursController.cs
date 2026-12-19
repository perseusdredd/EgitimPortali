using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EgitimPortali.Controllers;

// Yönetim panelindeki kurs işlemleri (liste, ekle, düzenle, sil).
// [Authorize(Roles="Admin,Egitmen")]: giriş yapmış ve rolü Admin ya da Eğitmen olan kullanıcı girebilir. Silme sadece Admin'e açık.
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

    // Kurs listesi
    public IActionResult Index()
    {
        var kurslar = _kursRepository.GetList();
        return View(kurslar);
    }

    // GET: boş ekleme formu (eğitmen eklerken kendi adı hazır gelir)
    public async Task<IActionResult> Add()
    {
        KategorileriDoldur();
        var kullanici = await _userManager.GetUserAsync(User);
        return View(new KursViewModel { Egitmen = User.IsInRole("Egitmen") ? kullanici?.AdSoyad ?? "" : "" });
    }

    // POST: form gönderilince kursu kaydeder
    [HttpPost]
    public IActionResult Add(KursViewModel model)
    {
        if (!ModelState.IsValid) // doğrulama hatası varsa formu geri göster
        {
            KategorileriDoldur();
            return View(model);
        }
        _kursRepository.Add(Eslestir(new Kurs(), model));
        TempData["Basari"] = "Kurs eklendi.";
        return RedirectToAction("Index");
    }

    // GET /Kurs/Update/3: mevcut kursun bilgileriyle dolu form
    public IActionResult Update(int id)
    {
        var kurs = _kursRepository.GetById(id);
        if (kurs == null) return NotFound(); // böyle bir kurs yoksa 404
        KategorileriDoldur();
        return View(new KursViewModel
        {
            Baslik = kurs.Baslik, Aciklama = kurs.Aciklama, Egitmen = kurs.Egitmen, Fiyat = kurs.Fiyat,
            SureSaat = kurs.SureSaat, Seviye = kurs.Seviye, Yayinda = kurs.Yayinda, KategoriId = kurs.KategoriId
        });
    }

    // POST /Kurs/Update/3: değişiklikleri kaydeder
    [HttpPost]
    public IActionResult Update(int id, KursViewModel model)
    {
        if (!ModelState.IsValid)
        {
            KategorileriDoldur();
            return View(model);
        }
        var kurs = _kursRepository.GetById(id);
        if (kurs == null) return NotFound();
        _kursRepository.Update(Eslestir(kurs, model));
        TempData["Basari"] = "Kurs güncellendi.";
        return RedirectToAction("Index");
    }

    // AJAX ile çağrılır (Views/Kurs/Index.cshtml içindeki $.post). Sayfa yenilenmez, sadece "200 OK" döner.
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        _kursRepository.Delete(id);
        return Ok();
    }

    // Formdaki kategori açılır listesini doldurur
    private void KategorileriDoldur()
    {
        ViewBag.Kategoriler = new SelectList(_kategoriRepository.GetList(), "Id", "Ad");
        ViewBag.Seviyeler = new SelectList(new[] { "Başlangıç", "Orta", "İleri" });
    }

    // ViewModel'deki değerleri Kurs'a kopyalar
    private static Kurs Eslestir(Kurs kurs, KursViewModel model)
    {
        kurs.Baslik = model.Baslik;
        kurs.Aciklama = model.Aciklama;
        kurs.Egitmen = model.Egitmen;
        kurs.Fiyat = model.Fiyat;
        kurs.SureSaat = model.SureSaat;
        kurs.Seviye = model.Seviye;
        kurs.Yayinda = model.Yayinda;
        kurs.KategoriId = model.KategoriId;
        return kurs;
    }
}
