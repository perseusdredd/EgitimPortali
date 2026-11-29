using EgitimPortali.Data;
using EgitimPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EgitimPortali.Controllers;

public class HomeController(IRepository<Kurs> kurslar) : Controller
{
    public IActionResult Index() => View(kurslar.GetAll().Include(k => k.Kategori).ToList());
}
