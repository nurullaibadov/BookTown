using BookTown.Domain.Entities;
using BookTown.Domain.Enums;
using BookTown.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookTown.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookTownDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager);
        await SeedAdminUserAsync(userManager);
        await SeedCategoriesAsync(context);
        await SeedAuthorsAsync(context);
        await SeedBooksAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "User", "Editor" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<AppUser> userManager)
    {
        var admin = await userManager.FindByEmailAsync("admin@booktown.com");
        if (admin == null)
        {
            admin = new AppUser
            {
                FirstName = "Admin",
                LastName = "BookTown",
                Email = "admin@booktown.com",
                UserName = "admin",
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        var editor = await userManager.FindByEmailAsync("editor@booktown.com");
        if (editor == null)
        {
            editor = new AppUser
            {
                FirstName = "Editör",
                LastName = "BookTown",
                Email = "editor@booktown.com",
                UserName = "editor",
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(editor, "Editor123!");
            await userManager.AddToRoleAsync(editor, "Editor");
        }
    }

    private static async Task SeedCategoriesAsync(BookTownDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "Roman", Slug = "roman", Description = "Yerli ve yabancı romanlar", IsActive = true, DisplayOrder = 1 },
            new() { Name = "Bilim Kurgu", Slug = "bilim-kurgu", Description = "Bilim kurgu kitapları", IsActive = true, DisplayOrder = 2 },
            new() { Name = "Tarih", Slug = "tarih", Description = "Tarih kitapları", IsActive = true, DisplayOrder = 3 },
            new() { Name = "Kişisel Gelişim", Slug = "kisisel-gelisim", Description = "Kişisel gelişim kitapları", IsActive = true, DisplayOrder = 4 },
            new() { Name = "Felsefe", Slug = "felsefe", Description = "Felsefe kitapları", IsActive = true, DisplayOrder = 5 },
            new() { Name = "Çocuk", Slug = "cocuk", Description = "Çocuk kitapları", IsActive = true, DisplayOrder = 6 },
            new() { Name = "Biyografi", Slug = "biyografi", Description = "Biyografi ve otobiyografi", IsActive = true, DisplayOrder = 7 },
            new() { Name = "Şiir", Slug = "siir", Description = "Şiir kitapları", IsActive = true, DisplayOrder = 8 },
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAuthorsAsync(BookTownDbContext context)
    {
        if (await context.Authors.AnyAsync()) return;

        var authors = new List<Author>
        {
            new() { FirstName = "Orhan", LastName = "Pamuk", Bio = "Nobel ödüllü Türk yazar.", Nationality = "Türk", IsActive = true },
            new() { FirstName = "Sabahattin", LastName = "Ali", Bio = "Türk yazar ve şair.", Nationality = "Türk", IsActive = true },
            new() { FirstName = "Yaşar", LastName = "Kemal", Bio = "Türk romancı.", Nationality = "Türk", IsActive = true },
            new() { FirstName = "George", LastName = "Orwell", Bio = "İngiliz romancı ve deneme yazarı.", Nationality = "İngiliz", IsActive = true },
            new() { FirstName = "Franz", LastName = "Kafka", Bio = "Alman dili kullanan Bohem yazar.", Nationality = "Çek", IsActive = true },
            new() { FirstName = "Fyodor", LastName = "Dostoyevski", Bio = "Rus roman ve deneme yazarı.", Nationality = "Rus", IsActive = true },
            new() { FirstName = "Albert", LastName = "Camus", Bio = "Fransız yazar ve filozof.", Nationality = "Fransız", IsActive = true },
            new() { FirstName = "Leo", LastName = "Tolstoy", Bio = "Rus yazar.", Nationality = "Rus", IsActive = true },
        };

        await context.Authors.AddRangeAsync(authors);
        await context.SaveChangesAsync();
    }

    private static async Task SeedBooksAsync(BookTownDbContext context)
    {
        if (await context.Books.AnyAsync()) return;

        var books = new List<Book>
        {
            new() { Title = "Kar", ISBN = "9789750718533", Description = "Orhan Pamuk'un ödüllü romanı.", Price = 75.00m, StockQuantity = 50, PageCount = 448, Language = "Turkish", PublishedDate = new DateTime(2002, 1, 1), Publisher = "İletişim Yayınları", CategoryId = 1, AuthorId = 1, Status = BookStatus.Active },
            new() { Title = "Masumiyet Müzesi", ISBN = "9789750718540", Description = "İstanbul'da geçen bir aşk romanı.", Price = 85.00m, StockQuantity = 30, PageCount = 576, Language = "Turkish", PublishedDate = new DateTime(2008, 1, 1), Publisher = "İletişim Yayınları", CategoryId = 1, AuthorId = 1, Status = BookStatus.Active },
            new() { Title = "Kürk Mantolu Madonna", ISBN = "9789750718541", Description = "Sabahattin Ali'nin başyapıtı.", Price = 45.00m, StockQuantity = 100, PageCount = 160, Language = "Turkish", PublishedDate = new DateTime(1943, 1, 1), Publisher = "Yapı Kredi Yayınları", CategoryId = 1, AuthorId = 2, Status = BookStatus.Active },
            new() { Title = "İnce Memed", ISBN = "9789750718542", Description = "Yaşar Kemal'in şaheser romanı.", Price = 65.00m, StockQuantity = 40, PageCount = 384, Language = "Turkish", PublishedDate = new DateTime(1955, 1, 1), Publisher = "Yapı Kredi Yayınları", CategoryId = 1, AuthorId = 3, Status = BookStatus.Active },
            new() { Title = "1984", ISBN = "9789750718543", Description = "George Orwell'ın distopik romanı.", Price = 55.00m, StockQuantity = 75, PageCount = 352, Language = "Turkish", PublishedDate = new DateTime(1949, 1, 1), Publisher = "Can Yayınları", CategoryId = 2, AuthorId = 4, Status = BookStatus.Active },
            new() { Title = "Hayvan Çiftliği", ISBN = "9789750718544", Description = "Toplumsal bir hiciv masalı.", Price = 40.00m, StockQuantity = 60, PageCount = 144, Language = "Turkish", PublishedDate = new DateTime(1945, 1, 1), Publisher = "Can Yayınları", CategoryId = 1, AuthorId = 4, Status = BookStatus.Active },
            new() { Title = "Dönüşüm", ISBN = "9789750718545", Description = "Kafka'nın en ünlü eseri.", Price = 35.00m, StockQuantity = 45, PageCount = 128, Language = "Turkish", PublishedDate = new DateTime(1915, 1, 1), Publisher = "İş Bankası Kültür Yayınları", CategoryId = 1, AuthorId = 5, Status = BookStatus.Active },
            new() { Title = "Suç ve Ceza", ISBN = "9789750718546", Description = "Dostoyevski'nin psikolojik romanı.", Price = 80.00m, StockQuantity = 55, PageCount = 640, Language = "Turkish", PublishedDate = new DateTime(1866, 1, 1), Publisher = "İş Bankası Kültür Yayınları", CategoryId = 1, AuthorId = 6, Status = BookStatus.Active },
            new() { Title = "Yabancı", ISBN = "9789750718547", Description = "Camus'nün varoluşçu romanı.", Price = 42.00m, StockQuantity = 35, PageCount = 128, Language = "Turkish", PublishedDate = new DateTime(1942, 1, 1), Publisher = "Can Yayınları", CategoryId = 1, AuthorId = 7, Status = BookStatus.Active },
            new() { Title = "Savaş ve Barış", ISBN = "9789750718548", Description = "Tolstoy'un tarihi destanı.", Price = 120.00m, StockQuantity = 20, PageCount = 1392, Language = "Turkish", PublishedDate = new DateTime(1869, 1, 1), Publisher = "İş Bankası Kültür Yayınları", CategoryId = 3, AuthorId = 8, Status = BookStatus.Active },
        };

        await context.Books.AddRangeAsync(books);
        await context.SaveChangesAsync();
    }
}
