using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Controllers;

// KULLANICI TARAFI kurs sayfaları: katalog, kurs detayı, kursa kayıt ve "Kurslarım".
// (Yönetim panelindeki kurs işlemleri KursController'dadır; ikisi karışmasın diye ayrı tutuldu.)
public class KurslarController : Controller
{
    private readonly KursRepository _kursRepository;
    private readonly KategoriRepository _kategoriRepository;
    private readonly KayitRepository _kayitRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<KayitHub> _hub; // sunucudan yönetim paneline canlı mesaj göndermek için

    public KurslarController(KursRepository kursRepository, KategoriRepository kategoriRepository,
        KayitRepository kayitRepository, UserManager<AppUser> userManager, IHubContext<KayitHub> hub)
    {
        _kursRepository = kursRepository;
        _kategoriRepository = kategoriRepository;
        _kayitRepository = kayitRepository;
        _userManager = userManager;
        _hub = hub;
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
        ViewBag.Kayit = kullaniciId == null ? null : _kayitRepository.Get(kullaniciId, id); // zaten kayıtlıysa bilgisi
        return View(kurs);
    }

    // POST /Kurslar/KayitOl/3 -> giriş yapmış kullanıcıyı kursa yazar ve yöneticilere SignalR ile haber verir
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> KayitOl(int id)
    {
        var kurs = _kursRepository.GetById(id);
        if (kurs == null || !kurs.Yayinda) return NotFound();

        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return Challenge();

        if (_kayitRepository.Get(kullanici.Id, id) != null)
        {
            TempData["Bilgi"] = "Bu kursa zaten kayıtlısınız.";
            return RedirectToAction("Kurslarim");
        }

        var kayit = new Kayit { KullaniciId = kullanici.Id, KursId = id, Tarih = DateTime.Now, Ilerleme = 0 };
        _kayitRepository.Add(kayit);

        // SIGNALR: "YeniKayit" olayını yönetici grubundaki herkese gönderir (panel sayfası bunu dinler)
        await _hub.Clients.Group(KayitHub.Grup).SendAsync("YeniKayit", new
        {
            id = kayit.Id,
            ogrenci = kullanici.AdSoyad,
            kurs = kurs.Baslik,
            kursId = kurs.Id,
            tarih = kayit.Tarih.ToString("dd.MM.yyyy HH:mm")
        });

        TempData["Basari"] = $"\"{kurs.Baslik}\" kursuna kayıt oldunuz. İyi çalışmalar!";
        return RedirectToAction("Kurslarim");
    }

    // GET /Kurslar/Kurslarim -> öğrencinin kayıtlı olduğu kurslar ve ilerlemesi
    [Authorize]
    public IActionResult Kurslarim()
    {
        var kullaniciId = _userManager.GetUserId(User)!;
        return View(_kayitRepository.GetByKullanici(kullaniciId));
    }

    // AJAX: "İlerlemeyi güncelle" - sayfa yenilenmeden yüzde değişir (0-100)
    [Authorize]
    [HttpPost]
    public IActionResult Ilerleme(int id, int yuzde)
    {
        var kayit = _kayitRepository.GetById(id);
        if (kayit == null || kayit.KullaniciId != _userManager.GetUserId(User)) return NotFound(); // başkasının kaydına dokunulamaz
        kayit.Ilerleme = Math.Clamp(yuzde, 0, 100);
        _kayitRepository.Update(kayit);
        return Json(new { yuzde = kayit.Ilerleme });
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
