# 📚 BookTown — ASP.NET Core 8 Onion Architecture

Tam kapsamlı kitap satış platformu REST API'si.  
**Stack:** ASP.NET Core 8 · SQL Server · Entity Framework Core 8 · Identity · JWT · AutoMapper · FluentValidation · Serilog · MailKit

---

## 🏗️ Mimari (Onion Architecture)

```
BookTown/
├── src/
│   ├── BookTown.Domain          ← Entity'ler, Enum'lar, BaseEntity
│   ├── BookTown.Application     ← Interface'ler, DTO'lar, Validator'lar, Mapper'lar
│   ├── BookTown.Infrastructure  ← EF Core, Repository, Service implementasyonları
│   └── BookTown.API             ← Controller'lar, Middleware, Program.cs
```

### Katman Bağımlılıkları
```
API → Application ← Infrastructure
         ↑
       Domain
```
**Domain** hiçbir katmana bağımlı değildir.  
**Application** yalnızca Domain'e bağımlıdır.  
**Infrastructure** Application'a bağımlıdır (interface'leri implement eder).  
**API** Application + Infrastructure'a bağımlıdır.

---

## 🚀 Kurulum

### Gereksinimler
- .NET 8 SDK
- SQL Server (LocalDB / Express / Full)
- Visual Studio 2022 veya VS Code

### 1. Projeyi klonla / aç
```bash
cd BookTown
```

### 2. Connection string ayarla
`src/BookTown.API/appsettings.json` dosyasındaki `DefaultConnection` değerini kendi SQL Server'ınıza göre güncelleyin.

### 3. Migration uygula ve veritabanı oluştur
```bash
cd src/BookTown.API
dotnet ef migrations add InitialCreate --project ../BookTown.Infrastructure --startup-project .
dotnet ef database update --project ../BookTown.Infrastructure --startup-project .
```

### 4. Uygulamayı çalıştır
```bash
dotnet run --project src/BookTown.API
```

Uygulama başladığında otomatik olarak:
- Rolleri oluşturur (Admin, Editor, User)
- Admin kullanıcısı oluşturur
- Örnek kategoriler, yazarlar ve kitaplar ekler

### 5. Swagger UI
```
https://localhost:{port}/swagger
```

---

## 🔑 Varsayılan Hesaplar

| Kullanıcı | E-posta              | Şifre       | Rol    |
|-----------|----------------------|-------------|--------|
| Admin     | admin@booktown.com   | Admin123!   | Admin  |
| Editör    | editor@booktown.com  | Editor123!  | Editor |

---

## 📡 API Endpoint'leri

### Auth
| Method | Endpoint                        | Açıklama               | Yetki      |
|--------|---------------------------------|------------------------|------------|
| POST   | /api/auth/register              | Kayıt ol               | Herkese açık |
| POST   | /api/auth/login                 | Giriş yap              | Herkese açık |
| POST   | /api/auth/refresh-token         | Token yenile           | Herkese açık |
| POST   | /api/auth/forgot-password       | Şifre sıfırlama e-postası | Herkese açık |
| POST   | /api/auth/reset-password        | Şifre sıfırla          | Herkese açık |
| POST   | /api/auth/change-password       | Şifre değiştir         | Giriş gerekli |
| POST   | /api/auth/logout                | Çıkış yap              | Giriş gerekli |
| GET    | /api/auth/confirm-email         | E-posta onayla         | Herkese açık |

### Books
| Method | Endpoint                | Açıklama               | Yetki         |
|--------|-------------------------|------------------------|---------------|
| GET    | /api/books              | Kitap listesi (filtreli) | Herkese açık |
| GET    | /api/books/{id}         | Kitap detayı           | Herkese açık  |
| GET    | /api/books/search       | Kitap ara              | Herkese açık  |
| GET    | /api/books/featured     | Öne çıkan kitaplar     | Herkese açık  |
| POST   | /api/books              | Kitap ekle             | Admin/Editor  |
| PUT    | /api/books/{id}         | Kitap güncelle         | Admin/Editor  |
| DELETE | /api/books/{id}         | Kitap sil              | Admin         |

### Categories
| Method | Endpoint                   | Açıklama           | Yetki        |
|--------|----------------------------|--------------------|--------------|
| GET    | /api/categories            | Tüm kategoriler    | Herkese açık |
| GET    | /api/categories/{id}       | Kategori detayı    | Herkese açık |
| POST   | /api/categories            | Kategori ekle      | Admin/Editor |
| PUT    | /api/categories/{id}       | Kategori güncelle  | Admin/Editor |
| DELETE | /api/categories/{id}       | Kategori sil       | Admin        |

### Authors
| Method | Endpoint             | Açıklama          | Yetki        |
|--------|----------------------|-------------------|--------------|
| GET    | /api/authors         | Tüm yazarlar      | Herkese açık |
| GET    | /api/authors/{id}    | Yazar detayı      | Herkese açık |
| POST   | /api/authors         | Yazar ekle        | Admin/Editor |
| PUT    | /api/authors/{id}    | Yazar güncelle    | Admin/Editor |
| DELETE | /api/authors/{id}    | Yazar sil         | Admin        |

### Orders
| Method | Endpoint                      | Açıklama                    | Yetki     |
|--------|-------------------------------|-----------------------------|-----------|
| GET    | /api/orders                   | Tüm siparişler              | Admin     |
| GET    | /api/orders/my-orders         | Benim siparişlerim          | Giriş     |
| GET    | /api/orders/{id}              | Sipariş detayı              | Giriş     |
| POST   | /api/orders                   | Sipariş oluştur             | Giriş     |
| PATCH  | /api/orders/{id}/status       | Sipariş durumu güncelle     | Admin     |
| POST   | /api/orders/{id}/cancel       | Sipariş iptal et            | Giriş     |

### Users (Admin Panel)
| Method | Endpoint                        | Açıklama                  | Yetki   |
|--------|---------------------------------|---------------------------|---------|
| GET    | /api/users                      | Tüm kullanıcılar          | Admin   |
| GET    | /api/users/{id}                 | Kullanıcı detayı          | Admin   |
| GET    | /api/users/me                   | Kendi profil              | Giriş   |
| PUT    | /api/users/me                   | Profil güncelle           | Giriş   |
| PATCH  | /api/users/{id}/toggle-status   | Aktif/Pasif yap           | Admin   |
| PATCH  | /api/users/{id}/assign-role     | Rol ata                   | Admin   |

### Cart
| Method | Endpoint             | Açıklama              | Yetki |
|--------|----------------------|-----------------------|-------|
| GET    | /api/cart            | Sepeti getir          | Giriş |
| POST   | /api/cart            | Sepete ekle           | Giriş |
| PUT    | /api/cart/{bookId}   | Miktarı güncelle      | Giriş |
| DELETE | /api/cart/{bookId}   | Üründen çıkar         | Giriş |
| DELETE | /api/cart            | Sepeti temizle        | Giriş |

### Wishlist
| Method | Endpoint                    | Açıklama          | Yetki |
|--------|-----------------------------|-------------------|-------|
| GET    | /api/wishlist               | İstek listesi     | Giriş |
| POST   | /api/wishlist/{bookId}      | Listeye ekle      | Giriş |
| DELETE | /api/wishlist/{bookId}      | Listeden çıkar    | Giriş |

### Reviews
| Method | Endpoint                              | Açıklama           | Yetki |
|--------|---------------------------------------|--------------------|-------|
| GET    | /api/reviews/books/{bookId}/reviews   | Kitap yorumları    | Herkese açık |
| POST   | /api/reviews                          | Yorum ekle         | Giriş |
| PATCH  | /api/reviews/{id}/approve             | Yorumu onayla      | Admin |
| DELETE | /api/reviews/{id}                     | Yorumu sil         | Admin |

---

## 📦 NuGet Paketleri

### BookTown.Application
| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| AutoMapper | 13.0.1 | Object-to-object mapping |
| FluentValidation | 11.9.2 | Model doğrulama |
| FluentValidation.DependencyInjectionExtensions | 11.9.2 | DI entegrasyonu |
| MediatR | 12.2.0 | CQRS / Mediator pattern (opsiyonel) |

### BookTown.Infrastructure
| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| Microsoft.EntityFrameworkCore | 8.0.3 | ORM |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.3 | SQL Server provider |
| Microsoft.EntityFrameworkCore.Tools | 8.0.3 | Migration araçları |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.3 | Identity + EF |
| Microsoft.IdentityModel.Tokens | 7.5.1 | JWT token yönetimi |
| System.IdentityModel.Tokens.Jwt | 7.5.1 | JWT oluşturma/doğrulama |
| MailKit | 4.5.0 | E-posta gönderme |
| MimeKit | 4.5.0 | E-posta mesaj oluşturma |

### BookTown.API
| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.3 | JWT middleware |
| Swashbuckle.AspNetCore | 6.5.0 | Swagger / OpenAPI |
| Serilog.AspNetCore | 8.0.1 | Structured logging |
| Serilog.Sinks.Console | 5.0.1 | Console loglama |
| Serilog.Sinks.File | 5.0.0 | Dosya loglama |

---

## 🔒 Güvenlik

- **JWT Bearer** token tabanlı kimlik doğrulama
- **Refresh Token** ile sessiz token yenileme
- **Rol tabanlı yetkilendirme:** Admin, Editor, User
- **Şifre kilitleme:** 5 başarısız girişte 15 dakika kilitlenir
- **Soft Delete:** Hiçbir veri fiziksel olarak silinmez
- **Global Query Filter:** Silinmiş kayıtlar sorgulara dahil edilmez

---

## 🗂️ Generic Repository Pattern

```csharp
IGenericRepository<T>
├── GetByIdAsync(id)
├── GetAllAsync()
├── FindAsync(predicate)
├── FirstOrDefaultAsync(predicate)
├── AnyAsync(predicate)
├── CountAsync(predicate?)
├── AddAsync(entity)
├── AddRangeAsync(entities)
├── UpdateAsync(entity)
├── DeleteAsync(entity)
├── SoftDeleteAsync(id)
└── Query()  ← IQueryable için
```

Unit of Work üzerinden erişilir:
```csharp
_uow.Books.GetBookWithDetailsAsync(id);
_uow.SaveChangesAsync();
```

---

## 📁 Tam Proje Yapısı

```
BookTown/
├── BookTown.sln
└── src/
    ├── BookTown.Domain/
    │   ├── Common/BaseEntity.cs
    │   ├── Enums/Enums.cs
    │   └── Entities/
    │       ├── Book.cs
    │       ├── Category.cs
    │       ├── Author.cs
    │       ├── AppUser.cs
    │       └── OrderAndMore.cs  (Order, OrderItem, Review, WishlistItem, CartItem)
    │
    ├── BookTown.Application/
    │   ├── DTOs/
    │   │   ├── Auth/AuthDtos.cs
    │   │   ├── Book/BookDtos.cs
    │   │   ├── Category/CategoryDtos.cs
    │   │   ├── Author/AuthorDtos.cs
    │   │   ├── Order/OrderDtos.cs
    │   │   ├── User/UserDtos.cs
    │   │   └── Common/CommonDtos.cs
    │   ├── Interfaces/
    │   │   ├── Repositories/ (IGenericRepository, IUnitOfWork, spesifik repo'lar)
    │   │   └── Services/ (IAuthService, IBookService, vb.)
    │   ├── Mappings/MappingProfile.cs
    │   ├── Validators/Validators.cs
    │   └── Extensions/ApplicationServiceRegistration.cs
    │
    ├── BookTown.Infrastructure/
    │   ├── Data/
    │   │   ├── BookTownDbContext.cs
    │   │   ├── Configurations/EntityConfigurations.cs
    │   │   └── Seed/DatabaseSeeder.cs
    │   ├── Repositories/
    │   │   ├── GenericRepository.cs
    │   │   ├── Repositories.cs  (tüm spesifik repo'lar)
    │   │   └── UnitOfWork.cs
    │   ├── Services/
    │   │   ├── Settings.cs  (JwtSettings, EmailSettings)
    │   │   ├── AuthService.cs
    │   │   ├── BookCategoryAuthorService.cs
    │   │   ├── OtherServices.cs  (Order, User, Cart, Wishlist, Review)
    │   │   └── EmailService.cs
    │   └── Extensions/InfrastructureServiceRegistration.cs
    │
    └── BookTown.API/
        ├── Controllers/
        │   ├── BaseController.cs
        │   ├── AuthController.cs
        │   ├── BooksController.cs
        │   ├── CategoriesController.cs
        │   ├── AuthorsController.cs
        │   ├── OrdersController.cs
        │   ├── UsersController.cs
        │   ├── CartController.cs
        │   └── WishlistAndReviewsController.cs
        ├── Extensions/
        │   ├── ApiResponse.cs
        │   └── ApiServiceRegistration.cs
        ├── Middleware/ExceptionMiddleware.cs
        ├── appsettings.json
        ├── appsettings.Development.json
        └── Program.cs
```
