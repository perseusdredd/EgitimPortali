using EgitimPortali.Data;
using EgitimPortali.Hubs;
using EgitimPortali.Models;
using EgitimPortali.Repositories;
using Microsoft.AspNetCore.Identity;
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
builder.Services.AddScoped<KayitRepository>();
builder.Services.AddScoped<IstatistikRepository>();
builder.Services.AddScoped<DersRepository>();
builder.Services.AddScoped<SepetRepository>();
builder.Services.AddScoped<SiparisRepository>();

// ASP.NET IDENTITY: üyelik (kayıt, giriş, şifre hash'leme) ve ROL yönetimi hazır gelir.
// AddEntityFrameworkStores = kullanıcı ve rol bilgileri AppDbContext üzerinden SQL Server'a yazılır.
builder.Services.AddIdentity<AppUser, IdentityRole>(o =>
{
    o.Password.RequiredLength = 6;            // şifre kuralları (okul projesi için esnek tutuldu)
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireDigit = true;
    o.User.RequireUniqueEmail = true;         // aynı e-posta ile ikinci kayıt olmaz
}).AddEntityFrameworkStores<AppDbContext>();

// Cookie ile oturum: giriş yapınca tarayıcıya cookie verilir. Girişsiz biri korumalı sayfaya girerse LoginPath'e yönlenir,
// yetkisi olmayan (ör. öğrenci admin sayfasına girerse) AccessDeniedPath'e yönlenir.
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/ErisimEngellendi";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

// SignalR: sunucudan tarayıcıya anlık (canlı) mesaj göndermeyi sağlar.
builder.Services.AddSignalR();

var app = builder.Build();

// Açılışta veritabanını güncelle, roller + hazır kullanıcılar + demo eğitimleri ekle
using (var scope = app.Services.CreateScope())
{
    await VeriYukleyici.YukleAsync(scope.ServiceProvider);
}

app.UseStaticFiles();    // wwwroot içindeki css/js dosyalarını sunar
app.UseRouting();        // URL'yi controller/action'a eşler
app.UseAuthentication(); // kim olduğunu cookie'den okur (Authorization'dan ÖNCE gelmeli)
app.UseAuthorization();  // [Authorize] kurallarını uygular (örn. sadece Admin)

app.MapHub<KayitHub>("/hub/kayit"); // SignalR bağlantı adresi (yönetim paneli buraya bağlanır)

// Varsayılan adres: /Home/Index. /Kurs/Update/3 gibi adresler {controller}/{action}/{id} desenine uyar.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
