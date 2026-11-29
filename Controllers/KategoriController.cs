using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EgitimPortali.Controllers;

[Authorize(Roles = "Admin")]
public class KategoriController(IRepository<Kategori> kategoriler, IRepository<Kurs> kurslar) : Controller
{
    public IActionResult Index() => View(kategoriler.GetAll().ToList());

    [HttpPost]
    public IActionResult Ekle(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad)) TempData["Hata"] = "Kategori adı boş olamaz";
        else kategoriler.Add(new Kategori { Ad = ad.Trim() });
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Sil(int id)
    {
        var k = kategoriler.GetById(id);
        if (k == null) return NotFound();
        if (kurslar.GetAll().Any(x => x.KategoriId == id)) TempData["Hata"] = "Bu kategoride kurs var, silinemez";
        else kategoriler.Delete(k);
        return RedirectToAction("Index");
    }
}
