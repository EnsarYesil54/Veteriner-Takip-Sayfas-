# PatiCare — Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci numarası:** [Doldurulacak]  
**Adı soyadı:** Ensar Yeşil  
**Ders grubu:** [Doldurulacak]  
**GitHub bağlantısı:** [Doldurulacak]

## Aşama 01: MVC, Razor ve ortak sayfa düzeni.

Bu aşamaya kadar eklenenler:

- MVC, Razor ve ortak sayfa düzeni.

## Çalıştırma

.NET 10 SDK kurulu olmalıdır. Proje klasöründe:

```bash
dotnet restore
dotnet run
```

Yerel adres: https://localhost:7043. Gerekirse önce `dotnet dev-certs https --trust` çalıştırın. İlk kurulumda öğrenci numarası, ders grubu ve GitHub adresini kendi bilgilerinizle değiştirin. Sonraki aşamalar README dosyasını güncellediği için kendi bilgilerinizi koruyun.

Bu gelişim sürümü bütün ödev koşullarını tamamlamaz. Bu ortamda .NET SDK olmadığı için derlenip çalıştırılmadı. Veritabanı başlangıcı EnsureCreated kullanır; Migration henüz eklenmedi. Teslimden önce eksik CRUD işlemleri, MCP istemci kimlik doğrulama akışı ve gerçek ekran görüntüleri de tamamlanmalıdır.
