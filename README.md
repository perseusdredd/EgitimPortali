# Eğitim Portalı

İnternet Programcılığı I (MBIL 203) final projesi: ASP.NET Core MVC (.NET 8), SQL Server, Entity Framework Code-First, Repository deseni, Bootstrap 5.

## Çalıştırma

1. Visual Studio 2022'de aç ve çalıştır (ya da `dotnet run`). SQL Server LocalDB gerekir; bağlantı cümlesi `appsettings.json` içindedir.
2. Açılışta veritabanı otomatik güncellenir (`Migrate`), roller, hazır hesaplar ve demo eğitimler eklenir.
   Elle yapmak istersen: `dotnet ef database update`
3. Eski ara sınav veritabanı varsa yeni migration üstüne uygulanır (eski `Kullanicilar` tablosu kalkar, Identity tabloları gelir).

## Hazır hesaplar (demo)

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@egitim.com | Admin123 |
| Eğitmen | egitmen@egitim.com | Egitmen123 |
| Öğrenci | ogrenci@egitim.com | Ogrenci123 |

Diğer demo öğrencilerin hepsinin şifresi `Ogrenci123`.

## Özellikler

- **ASP.NET Identity** üyelik: kayıt ol, giriş, çıkış, şifre kuralları, hesap kilitleme.
- **Rol yönetimi:** Admin (her şey), Eğitmen (kurs ekler/düzenler, kayıtları görür), Öğrenci. Admin panelinden rol ekleme/silme ve kullanıcıya rol atama.
- **Yönetim paneli** (`/Panel`): KPI kutuları, aylık kayıt grafiği, popüler kurslar, kategori dağılımı; kurs, kategori, kullanıcı, rol ve kayıt yönetimi.
- **SignalR** (`/hub/kayit`): bir öğrenci kursa yazılınca yönetim paneli sayfa yenilenmeden sayaçları, grafiği ve listeyi günceller, bildirim gösterir.
- **AJAX:** kurs/kullanıcı/kayıt silme, öğrencinin ilerleme güncellemesi.
- **Kullanıcı sayfaları:** ana sayfa, arama/süzme destekli kurs kataloğu, kurs detayı (ders listesi), kursa kayıt, "Kurslarım" (ilerleme takibi).
- Tasarım: `dashboard-3` şablonunun sade/nötr görünümü Bootstrap 5 üzerine uyarlandı (`wwwroot/css/site.css`, `admin.css`).
