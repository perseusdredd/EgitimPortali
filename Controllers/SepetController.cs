using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EgitimPortali.Controllers;

// SEPET ve ÖRNEK ÖDEME (öğrenci tarafı): kursu sepete ekle -> sepeti onayla -> sipariş "Ödendi" olur ve kurslara kayıt açılır.
// Gerçek ödeme yoktur, kart bilgisi alınmaz; onaylanınca ödeme doğrudan başarılı sayılır.
[Authorize]
public class SepetController : Controller
{
    private readonly SepetRepository _sepetRepository;
    private readonly SiparisRepository _siparisRepository;
    private readonly KursRepository _kursRepository;
    private readonly KayitRepository _kayitRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<KayitHub> _hub; // sunucudan yönetim paneline canlı mesaj göndermek için

    public SepetController(SepetRepository sepetRepository, SiparisRepository siparisRepository, KursRepository kursRepository,
        KayitRepository kayitRepository, UserManager<AppUser> userManager, IHubContext<KayitHub> hub)
    {
        _sepetRepository = sepetRepository;
        _siparisRepository = siparisRepository;
        _kursRepository = kursRepository;
        _kayitRepository = kayitRepository;
        _userManager = userManager;
        _hub = hub;
    }

    // GET /Sepet -> sepetim
    public IActionResult Index()
    {
        return View(_sepetRepository.GetList(_userManager.GetUserId(User)!));
    }

    // POST /Sepet/Add -> kursu sepete ekler
    [HttpPost]
    public IActionResult Add(int kursId)
    {
        var kullaniciId = _userManager.GetUserId(User)!;
        var kurs = _kursRepository.GetById(kursId);
        if (kurs == null || !kurs.Yayinda) return NotFound();

        if (_kayitRepository.Get(kullaniciId, kursId) != null)
        {
            TempData["Bilgi"] = "Bu kursa zaten kayıtlısınız.";
            return RedirectToAction("Kurslarim", "Kurslar");
        }
        if (!_sepetRepository.Var(kullaniciId, kursId))
            _sepetRepository.Add(new SepetOgesi { KullaniciId = kullaniciId, KursId = kursId });
        TempData["Basari"] = $"\"{kurs.Baslik}\" sepete eklendi.";
        return RedirectToAction("Index");
    }

    // POST /Sepet/Remove -> kursu sepetten çıkarır
    [HttpPost]
    public IActionResult Remove(int kursId)
    {
        _sepetRepository.Delete(_userManager.GetUserId(User)!, kursId);
        return RedirectToAction("Index");
    }

    // POST /Sepet/Onayla -> SEPETİ ONAYLA: örnek ödeme anında "Ödendi" olur, kurslara kayıt açılır, yöneticilere SignalR ile haber gider
    [HttpPost]
    public async Task<IActionResult> Onayla()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return Challenge();

        var sonuc = _siparisRepository.SepetiOnayla(kullanici.Id);
        if (sonuc == null)
        {
            TempData["Hata"] = "Sepetinizde satın alınabilecek kurs yok.";
            return RedirectToAction("Index");
        }
        var (siparis, kayitlar) = sonuc.Value;

        // Her yeni kayıt için canlı bildirim: tüm adminlere + kursun sahibi eğitmene
        foreach (var kayit in kayitlar)
        {
            var kalem = siparis.Kalemler.First(i => i.KursId == kayit.KursId);
            var veri = new
            {
                id = kayit.Id, ogrenci = kullanici.AdSoyad, kurs = kalem.Kurs!.Baslik, kursId = kalem.KursId,
                tarih = kayit.Tarih.ToString("dd.MM.yyyy HH:mm"), tutar = kalem.Fiyat
            };
            await _hub.Clients.Group(KayitHub.Grup).SendAsync("YeniKayit", veri);
            if (kalem.Kurs.EgitmenId != null)
                await _hub.Clients.Group(KayitHub.EgitmenGrubu(kalem.Kurs.EgitmenId)).SendAsync("YeniKayit", veri);
        }
        return RedirectToAction("Tamam", new { id = siparis.Id });
    }

    // GET /Sepet/Tamam/7 -> ödeme sonrası teşekkür sayfası
    public IActionResult Tamam(int id)
    {
        var siparis = _siparisRepository.GetById(id);
        if (siparis == null || siparis.KullaniciId != _userManager.GetUserId(User)) return NotFound(); // başkasının siparişi açılamaz
        return View(siparis);
    }

    // GET /Sepet/Siparislerim -> geçmiş siparişler
    public IActionResult Siparislerim()
    {
        return View(_siparisRepository.GetByKullanici(_userManager.GetUserId(User)!));
    }
}
