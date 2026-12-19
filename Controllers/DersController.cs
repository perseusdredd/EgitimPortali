using EgitimPortali.Helpers;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

// Kurs içindeki derslerin (videoların) yönetimi: listele, ekle, düzenle, sil, video yükle.
// Admin her kursun, Eğitmen yalnızca KENDİ kursunun derslerini yönetebilir.
[Authorize(Roles = "Admin,Egitmen")]
public class DersController : Controller
{
    private const long MaxVideoBayt = 300L * 1024 * 1024;                 // 300 MB
    private static readonly string[] IzinliUzantilar = [".mp4", ".webm"]; // tarayıcıların oynatabildiği biçimler
    private const string VarsayilanVideo = "/video/ornek-ders.webm";      // dosya yüklenmezse kullanılan örnek video

    private readonly DersRepository _dersRepository;
    private readonly KursRepository _kursRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public DersController(DersRepository dersRepository, KursRepository kursRepository, UserManager<AppUser> userManager, IWebHostEnvironment env)
    {
        _dersRepository = dersRepository;
        _kursRepository = kursRepository;
        _userManager = userManager;
        _env = env;
    }

    // GET /Ders?kursId=3 -> kursun dersleri
    public IActionResult Index(int kursId)
    {
        var kurs = _kursRepository.GetById(kursId);
        if (kurs == null) return NotFound();
        if (!Yetkili(kurs)) return Forbid();
        ViewBag.Kurs = kurs;
        return View(_dersRepository.GetByKurs(kursId));
    }

    public IActionResult Add(int kursId)
    {
        var kurs = _kursRepository.GetById(kursId);
        if (kurs == null) return NotFound();
        if (!Yetkili(kurs)) return Forbid();
        ViewBag.Kurs = kurs;
        return View(new DersViewModel { Sira = _dersRepository.SonrakiSira(kursId) });
    }

    // Büyük video yükleyebilmek için istek boyutu sınırı bu işlemde 300 MB'a çıkarılır
    [HttpPost]
    [RequestSizeLimit(MaxVideoBayt + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxVideoBayt + 1024 * 1024)]
    public async Task<IActionResult> Add(int kursId, DersViewModel model, IFormFile? video)
    {
        var kurs = _kursRepository.GetById(kursId);
        if (kurs == null) return NotFound();
        if (!Yetkili(kurs)) return Forbid();

        VideoyuDogrula(video);
        if (!ModelState.IsValid)
        {
            ViewBag.Kurs = kurs;
            return View(model);
        }
        var yol = video is { Length: > 0 } ? await VideoKaydet(video) : VarsayilanVideo;
        _dersRepository.Add(new Ders { KursId = kursId, Baslik = model.Baslik, SureDakika = model.SureDakika, Sira = model.Sira, VideoYolu = yol });
        TempData["Basari"] = "Ders eklendi.";
        return RedirectToAction("Index", new { kursId });
    }

    public IActionResult Update(int id)
    {
        var ders = _dersRepository.GetById(id);
        if (ders == null) return NotFound();
        if (!Yetkili(ders.Kurs!)) return Forbid();
        ViewBag.Kurs = ders.Kurs;
        ViewBag.VideoYolu = ders.VideoYolu;
        return View(new DersViewModel { Baslik = ders.Baslik, SureDakika = ders.SureDakika, Sira = ders.Sira });
    }

    [HttpPost]
    [RequestSizeLimit(MaxVideoBayt + 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxVideoBayt + 1024 * 1024)]
    public async Task<IActionResult> Update(int id, DersViewModel model, IFormFile? video)
    {
        var ders = _dersRepository.GetById(id);
        if (ders == null) return NotFound();
        if (!Yetkili(ders.Kurs!)) return Forbid();

        VideoyuDogrula(video);
        if (!ModelState.IsValid)
        {
            ViewBag.Kurs = ders.Kurs;
            ViewBag.VideoYolu = ders.VideoYolu;
            return View(model);
        }
        if (video is { Length: > 0 })
        {
            var eski = ders.VideoYolu;
            ders.VideoYolu = await VideoKaydet(video);
            YuklenenVideoyuSil(eski); // yeni video gelince eski yüklenen dosya silinir (örnek video silinmez)
        }
        ders.Baslik = model.Baslik;
        ders.SureDakika = model.SureDakika;
        ders.Sira = model.Sira;
        _dersRepository.Update(ders);
        TempData["Basari"] = "Ders güncellendi.";
        return RedirectToAction("Index", new { kursId = ders.KursId });
    }

    // AJAX ile çağrılır. Yetkisiz kişiye 403 döner (AJAX'ta yönlendirme yerine hata görünsün diye).
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var ders = _dersRepository.GetById(id);
        if (ders == null) return NotFound();
        if (!Yetkili(ders.Kurs!)) return StatusCode(403, "Bu kursun dersini silme yetkiniz yok.");
        var video = ders.VideoYolu;
        _dersRepository.Delete(id);
        YuklenenVideoyuSil(video);
        return Ok();
    }

    private bool Yetkili(Kurs kurs) => KursYetki.Duzenleyebilir(User, _userManager.GetUserId(User), kurs);

    // Dosya türü ve boyutu kontrolü (hata mesajı forma eklenir)
    private void VideoyuDogrula(IFormFile? video)
    {
        if (video is not { Length: > 0 }) return;
        if (!IzinliUzantilar.Contains(Path.GetExtension(video.FileName).ToLowerInvariant()))
            ModelState.AddModelError("", "Sadece .mp4 veya .webm video yükleyebilirsiniz.");
        if (video.Length > MaxVideoBayt)
            ModelState.AddModelError("", "Video en fazla 300 MB olabilir.");
    }

    // Videoyu wwwroot/video/dersler altına rastgele adla kaydeder (dosya adı çakışmasın, kullanıcı adı yola karışmasın)
    private async Task<string> VideoKaydet(IFormFile video)
    {
        var klasor = Path.Combine(_env.WebRootPath, "video", "dersler");
        Directory.CreateDirectory(klasor);
        var ad = Guid.NewGuid().ToString("N") + Path.GetExtension(video.FileName).ToLowerInvariant();
        using (var akis = System.IO.File.Create(Path.Combine(klasor, ad)))
            await video.CopyToAsync(akis);
        return "/video/dersler/" + ad;
    }

    // Sadece bu controller'ın yüklediği dosyalar (video/dersler altındakiler) silinir
    private void YuklenenVideoyuSil(string? yol)
    {
        if (yol == null || !yol.StartsWith("/video/dersler/")) return;
        var dosya = Path.Combine(_env.WebRootPath, "video", "dersler", Path.GetFileName(yol));
        if (System.IO.File.Exists(dosya)) System.IO.File.Delete(dosya);
    }
}
