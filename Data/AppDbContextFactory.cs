using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EgitimPortali.Data;

// Sadece "dotnet ef migrations add ..." komutu için: araç veritabanı olmadan DbContext'i bu sınıf üzerinden kurar.
// Uygulama çalışırken kullanılmaz (orada Program.cs'deki ayar geçerli).
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var secenekler = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EgitimPortali;Trusted_Connection=True;").Options;
        return new AppDbContext(secenekler);
    }
}
