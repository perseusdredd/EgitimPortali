using EgitimPortali.Data;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// PROGRAM.CS = uygulamanın başlangıç noktası. Önce servisler kaydedilir, sonra istek hattı (pipeline) kurulur.
var builder = WebApplication.CreateBuilder(args);

// MVC'yi açar. Filtre: tüm POST isteklerinde CSRF (antiforgery) token kontrolü yapılır.
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Veritabanı bağlantısı: bağlantı cümlesi appsettings.json içindeki "Default" satırından gelir (SQL Server LocalDB).
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repository'ler: controller constructor'ında istediğinde sistem hazır nesneyi verir (Dependency Injection).
builder.Services.AddScoped<KursRepository>();
builder.Services.AddScoped<KategoriRepository>();
builder.Services.AddScoped<KullaniciRepository>();

// Cookie ile oturum: giriş yapınca tarayıcıya cookie verilir. Girişsiz biri korumalı sayfaya girerse LoginPath'e yönlenir.
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();

app.UseStaticFiles();    // wwwroot içindeki css/js dosyalarını sunar
app.UseRouting();        // URL'yi controller/action'a eşler
app.UseAuthentication(); // kim olduğunu cookie'den okur (Authorization'dan ÖNCE gelmeli)
app.UseAuthorization();  // [Authorize] kurallarını uygular (örn. sadece Admin)

// Varsayılan adres: /Home/Index. /Kurs/Update/3 gibi adresler {controller}/{action}/{id} desenine uyar.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
