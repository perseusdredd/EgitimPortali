using EgitimPortali.Data;
using EgitimPortali.Models;
using EgitimPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers;

[Authorize(Roles = "Admin")]
public class KursController(IRepository<Kurs> kurslar, IRepository<Kategori> kategoriler) : Controller
{
    public IActionResult Index() => View(kurslar.GetAll().Include(k => k.Kategori).ToList());

    public IActionResult Create() => Form(new KursViewModel());

    [HttpPost]
    public IActionResult Create(KursViewModel m)
    {
        if (!ModelState.IsValid) return Form(m);
        kurslar.Add(Eslestir(new Kurs(), m));
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var k = kurslar.GetById(id);
        if (k == null) return NotFound();
        return Form(new KursViewModel
        {
            Baslik = k.Baslik, Aciklama = k.Aciklama, Egitmen = k.Egitmen, Fiyat = k.Fiyat, KategoriId = k.KategoriId
        });
    }

    [HttpPost]
    public IActionResult Edit(int id, KursViewModel m)
    {
        if (!ModelState.IsValid) return Form(m);
        var k = kurslar.GetById(id);
        if (k == null) return NotFound();
        kurslar.Update(Eslestir(k, m));
        return RedirectToAction("Index");
    }

    // AJAX ile çağrılır: sayfa yenilenmeden satır silinir
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var k = kurslar.GetById(id);
        if (k == null) return NotFound();
        kurslar.Delete(k);
        return Ok();
    }

    // Form sayfasını kategori listesiyle birlikte gösterir
    IActionResult Form(KursViewModel m)
    {
        ViewBag.Kategoriler = new SelectList(kategoriler.GetAll().ToList(), "Id", "Ad");
        return View("Form", m);
    }

    // ViewModel'deki değerleri Kurs'a kopyalar
    static Kurs Eslestir(Kurs k, KursViewModel m)
    {
        k.Baslik = m.Baslik; k.Aciklama = m.Aciklama; k.Egitmen = m.Egitmen;
        k.Fiyat = m.Fiyat; k.KategoriId = m.KategoriId;
        return k;
    }
}
