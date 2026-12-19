using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// KULLANICI TARAFI kurs sayfaları: katalog, kurs detayı, kursa kayıt ve "Kurslarım".
// (Yönetim panelindeki kurs işlemleri KursController'dadır; ikisi karışmasın diye ayrı tutuldu.)
public class KurslarController : Controller
{
    private readonly KursRepository _kursRepository;
    private readonly KategoriRepository _kategoriRepository;
    private readonly KayitRepository _kayitRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly SepetRepository _sepetRepository;

    public KurslarController(KursRepository kursRepository, KategoriRepository kategoriRepository,
        KayitRepository kayitRepository, UserManager<AppUser> userManager, SepetRepository sepetRepository)
    {
        _kursRepository = kursRepository;
        _kategoriRepository = kategoriRepository;
        _kayitRepository = kayitRepository;
        _userManager = userManager;
        _sepetRepository = sepetRepository;
    }

    // GET /Kurslar?ara=c#&kategoriId=1&seviye=Orta -> arama ve süzme destekli katalog
    public IActionResult Index(string? ara, int? kategoriId, string? seviye)
    {
        ViewBag.Kategoriler = _kategoriRepository.GetList();
        ViewBag.Ara = ara;
        ViewBag.KategoriId = kategoriId;
        ViewBag.Seviye = seviye;
        return View(_kursRepository.GetKatalog(ara, kategoriId, seviye));
    }

    // GET /Kurslar/Detay/3 -> kurs ayrıntıları, ders listesi ve "Kursa Kayıt Ol" düğmesi
    public IActionResult Detay(int id)
    {
        var kurs = _kursRepository.GetDetay(id);
        if (kurs == null || (!kurs.Yayinda && !User.IsInRole("Admin") && !User.IsInRole("Egitmen"))) return NotFound();

        var kullaniciId = _userManager.GetUserId(User);
        var kayit = kullaniciId == null ? null : _kayitRepository.Get(kullaniciId, id); // zaten kayıtlıysa bilgisi
        ViewBag.Kayit = kayit;
        ViewBag.SepetteMi = kullaniciId != null && _sepetRepository.Var(kullaniciId, id);
        ViewBag.Izlenenler = kayit == null ? new HashSet<int>() : _kayitRepository.GetOynatici(kayit.Id)!.Izlemeler.Select(i => i.DersId).ToHashSet();
        return View(kurs);
    }

    // Eski "doğrudan kayıt" adresi artık yok: kayıt sepet üzerinden yapılır. Eski bağlantı/oturum dönüşü kurs detayına gider.
    public IActionResult KayitOl(int id)
    {
        return RedirectToAction("Detay", new { id });
    }

    // GET /Kurslar/Kurslarim -> öğrencinin kayıtlı olduğu kurslar ve ilerlemesi
    [Authorize]
    public IActionResult Kurslarim()
    {
        var kullaniciId = _userManager.GetUserId(User)!;
        return View(_kayitRepository.GetByKullanici(kullaniciId));
    }

    // GET /Kurslar/Izle/5?dersId=12 -> kurs oynatıcı: solda video, sağda tikli ders listesi (5 = kayıt numarası)
    [Authorize]
    public IActionResult Izle(int id, int? dersId)
    {
        var kayit = _kayitRepository.GetOynatici(id);
        if (kayit == null || kayit.KullaniciId != _userManager.GetUserId(User)) return NotFound(); // başkasının kaydı açılamaz

        var dersler = kayit.Kurs!.Dersler.OrderBy(d => d.Sira).ToList();
        if (dersler.Count == 0) { TempData["Bilgi"] = "Bu kursa henüz ders eklenmemiş."; return RedirectToAction("Kurslarim"); }
        var izlenenler = kayit.Izlemeler.Select(i => i.DersId).ToHashSet();
        // Açılacak ders: istenen ders; yoksa ilk izlenmemiş ders; hepsi izlendiyse ilk ders
        var secili = dersler.FirstOrDefault(d => d.Id == dersId) ?? dersler.FirstOrDefault(d => !izlenenler.Contains(d.Id)) ?? dersler[0];
        ViewBag.Dersler = dersler;
        ViewBag.Izlenenler = izlenenler;
        ViewBag.Secili = secili;
        return View(kayit);
    }

    // AJAX: video sonuna kadar izlenince çağrılır. Ders "izlendi" olarak kaydedilir, ilerleme yeniden hesaplanır.
    [Authorize]
    [HttpPost]
    public IActionResult DersiTamamla(int kayitId, int dersId)
    {
        var kayit = _kayitRepository.GetById(kayitId);
        if (kayit == null || kayit.KullaniciId != _userManager.GetUserId(User)) return NotFound();
        var kurs = _kursRepository.GetDetay(kayit.KursId);
        if (kurs == null || !kurs.Dersler.Any(d => d.Id == dersId)) return NotFound(); // ders bu kursa ait olmalı

        var (izlenen, toplam, ilerleme) = _kayitRepository.DersiTamamla(kayit, dersId);
        return Json(new { izlenen, toplam, ilerleme });
    }

    // POST /Kurslar/KaydiSil/5 -> kayıttan çıkma
    [Authorize]
    [HttpPost]
    public IActionResult KaydiSil(int id)
    {
        var kayit = _kayitRepository.GetById(id);
        if (kayit == null || kayit.KullaniciId != _userManager.GetUserId(User)) return NotFound();
        _kayitRepository.Delete(id);
        TempData["Bilgi"] = "Kayıt silindi.";
        return RedirectToAction("Kurslarim");
    }
}
