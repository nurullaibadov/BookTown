using Microsoft.Extensions.Options;
using BookTown.Application.Interfaces.Repositories;
using BookTown.Application.Interfaces.Services;
using BookTown.Infrastructure.Data;
using BookTown.Infrastructure.Identity;
using BookTown.Infrastructure.Mappings;
using BookTown.Infrastructure.Repositories;
using BookTown.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookTown.Infrastructure.Extensions;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<BookTownDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(BookTownDbContext).Assembly.FullName)));

        // Identity
        services.AddIdentity<AppUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<BookTownDbContext>()
        .AddDefaultTokenProviders();

        // Settings
        services.Configure<JwtSettings>(opts => configuration.GetSection("JwtSettings").Bind(opts));
        services.Configure<EmailSettings>(opts => configuration.GetSection("EmailSettings").Bind(opts));

        // AutoMapper — Infrastructure profiles (AppUser mappings)
        services.AddAutoMapper(typeof(InfrastructureMappingProfile));

        // Repositories & UoW
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IEmailService, EmailService>();

        return services;
    }
}
