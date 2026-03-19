using BookTown.API.Extensions;
using BookTown.Application.Extensions;
using BookTown.Infrastructure.Data.Seed;
using BookTown.Infrastructure.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Katmanların DI kaydı
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

// Seed işlemi (uygulama ilk açıldığında)
try
{
    await DatabaseSeeder.SeedAsync(app.Services);
    Log.Information("Database seed işlemi tamamlandı.");
}
catch (Exception ex)
{
    Log.Error(ex, "Database seed sırasında hata oluştu.");
}

// Middleware pipeline
app.UseApiMiddlewares();

Log.Information("BookTown API başlatıldı. Swagger: /swagger");
app.Run();
