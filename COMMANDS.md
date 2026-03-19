# ⚙️ BookTown — Komutlar ve Kurulum Adımları

## 1. NuGet Restore

```bash
dotnet restore
```

---

## 2. İlk Migration Oluştur

Proje kök dizininden (BookTown/ klasöründen) çalıştırın:

```bash
dotnet ef migrations add InitialCreate \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API \
  --output-dir Data/Migrations
```

### Windows (PowerShell / CMD):
```powershell
dotnet ef migrations add InitialCreate `
  --project src\BookTown.Infrastructure `
  --startup-project src\BookTown.API `
  --output-dir Data\Migrations
```

---

## 3. Veritabanını Oluştur / Güncelle

```bash
dotnet ef database update \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API
```

---

## 4. Yeni Migration Ekle (şema değişikliğinde)

```bash
dotnet ef migrations add <MigrationAdi> \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API \
  --output-dir Data/Migrations
```

---

## 5. Son Migration'ı Geri Al

```bash
dotnet ef migrations remove \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API
```

---

## 6. Uygulamayı Çalıştır

```bash
dotnet run --project src/BookTown.API
```

Swagger UI açılır: `http://localhost:5000/swagger`

---

## 7. Release Build

```bash
dotnet publish src/BookTown.API -c Release -o ./publish
```

---

## 8. EF Core Tools Kurulumu (yoksa)

```bash
dotnet tool install --global dotnet-ef
dotnet tool update --global dotnet-ef
```

---

## 9. Veritabanını Sıfırla (geliştirme ortamı)

```bash
dotnet ef database drop \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API \
  --force

dotnet ef database update \
  --project src/BookTown.Infrastructure \
  --startup-project src/BookTown.API
```

---

## 10. Varsayılan Giriş Bilgileri

| Kullanıcı | E-posta              | Şifre       | Rol    |
|-----------|----------------------|-------------|--------|
| Admin     | admin@booktown.com   | Admin123!   | Admin  |
| Editör    | editor@booktown.com  | Editor123!  | Editor |

---

## 11. appsettings.json — Connection String

SQL Server LocalDB:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BookTownDb;Trusted_Connection=True;"
```

SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=BookTownDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

SQL Server (kullanıcı adı/şifre):
```json
"DefaultConnection": "Server=localhost;Database=BookTownDb;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

---

## 12. JWT Secret Key

`appsettings.json` içindeki `SecretKey` en az 32 karakter olmalıdır.  
Production'da environment variable kullanın:

```bash
export JwtSettings__SecretKey="production-super-secret-key-min-32-chars"
```

---

## 13. Proje Yapısı Özeti

```
Domain        → Sıfır bağımlılık (sadece .NET BCL)
Application   → Yalnızca Domain'e bağımlı
Infrastructure→ Application + EF Core + Identity + JWT + MailKit
API           → Application + Infrastructure + JWT Middleware + Swagger
```
