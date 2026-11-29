using EgitimPortali.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Tüm POST isteklerinde CSRF (antiforgery) kontrolü
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/Login";
});

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // kim olduğunu cookie'den okur
app.UseAuthorization();  // [Authorize] kurallarını uygular
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
