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
| Eğitmen | egitmen@egitim.com (Ali Veli: C# ve Nesne Tabanlı Programlama kurslarının sahibi) | Egitmen123 |
| Öğrenci | ogrenci@egitim.com | Ogrenci123 |

Diğer demo eğitmenler (şifre `Egitmen123`): zeynep.kaya, elif.sahin, mehmet.demir, ayse.yilmaz, can.ozturk `@ornek.com`.
Diğer demo öğrencilerin hepsinin şifresi `Ogrenci123`.

## Özellikler

- **ASP.NET Identity** üyelik: kayıt ol, giriş, çıkış, şifre kuralları, hesap kilitleme.
- **Rol yönetimi:** Admin (her şey), Eğitmen (kurs ekler/düzenler, kayıtları görür), Öğrenci. Admin panelinden rol ekleme/silme ve kullanıcıya rol atama.
- **Yönetim paneli** (`/Panel`): KPI kutuları, aylık kayıt grafiği, popüler kurslar, kategori dağılımı; kurs, kategori, kullanıcı, rol ve kayıt yönetimi.
- **SignalR** (`/hub/kayit`): sepet onaylanıp kursa kayıt açılınca yönetim paneli sayfa yenilenmeden sayaçları, geliri, grafiği ve listeyi günceller, bildirim gösterir. Admin her kaydı, eğitmen yalnızca kendi kurslarının kaydını alır.
- **Kurs sahipliği:** Her kursun bir eğitmeni (sahibi) vardır. Eğitmen yalnızca kendi kurslarını görür, düzenler, derslerini yönetir; başkasının kursuna girerse "erişim engellendi" alır. Admin hepsini yönetir.
- **Ders/video yönetimi** (`/Ders?kursId=…`): Admin ve eğitmen derse video yükler (.mp4/.webm, en fazla 300 MB), başlık/süre/sıra düzenler, dersi siler. Dosya seçilmezse örnek 10 sn'lik video kullanılır. Yüklenenler `wwwroot/video/dersler` altına kaydedilir (git'e girmez).
- **Sepet ve örnek ödeme:** Öğrenci kursu sepete ekler, "Sepeti Onayla" der; sipariş doğrudan **Ödendi** olur, kurslara kayıt açılır (gerçek ödeme/kart yoktur). Siparişlerim, admin/eğitmen için Siparişler sayfası ve panelde gelir rakamı vardır.
- **Videolu dersler:** Kurslarım'da her ders bir videodur; video sonuna kadar izlenince ders tiklenir, ilerleme yüzdesi izlenen ders sayısından hesaplanır (ileri sarma engellenir).
- **AJAX:** kurs/kullanıcı/kayıt silme, öğrencinin ilerleme güncellemesi.
- **Kullanıcı sayfaları:** ana sayfa, arama/süzme destekli kurs kataloğu, kurs detayı (ders listesi), kursa kayıt, "Kurslarım" (ilerleme takibi).
- Tasarım: `dashboard-3` şablonunun sade/nötr görünümü Bootstrap 5 üzerine uyarlandı (`wwwroot/css/site.css`, `admin.css`).
