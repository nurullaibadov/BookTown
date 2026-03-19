using BookTown.Application.Interfaces.Repositories;
using BookTown.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTown.API.Controllers;

/// <summary>
/// Admin panel dashboard istatistikleri
/// </summary>
[Tags("Admin")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : BaseController
{
    private readonly IUnitOfWork _uow;

    public AdminController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    /// <summary>Dashboard özet istatistikleri</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var totalBooks       = await _uow.Books.CountAsync();
        var totalCategories  = await _uow.Categories.CountAsync();
        var totalAuthors     = await _uow.Authors.CountAsync();
        var totalOrders      = await _uow.Orders.CountAsync();
        var pendingOrders    = await _uow.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        var processingOrders = await _uow.Orders.CountAsync(o => o.Status == OrderStatus.Processing);
        var outOfStockBooks  = await _uow.Books.CountAsync(b => b.StockQuantity == 0);
        var pendingReviews   = await _uow.Reviews.CountAsync(r => !r.IsApproved);

        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var revenueLastMonth = await _uow.Orders.Query()
            .Where(o => o.CreatedAt >= thirtyDaysAgo && o.PaymentStatus == PaymentStatus.Completed)
            .SumAsync(o => (decimal?)o.FinalAmount) ?? 0;

        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
        var weeklyOrders = await _uow.Orders.CountAsync(o => o.CreatedAt >= sevenDaysAgo);

        return Ok(new
        {
            success = true,
            data = new
            {
                totalBooks, totalCategories, totalAuthors, totalOrders,
                pendingOrders, processingOrders, outOfStockBooks, pendingReviews,
                revenueLastThirtyDays = revenueLastMonth,
                ordersLastSevenDays = weeklyOrders
            }
        });
    }

    /// <summary>En çok satan kitaplar (Top 10)</summary>
    [HttpGet("top-books")]
    public async Task<IActionResult> GetTopBooks([FromQuery] int count = 10)
    {
        var topBooks = await _uow.Orders.Query()
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SelectMany(o => o.OrderItems)
            .GroupBy(oi => new { oi.BookId, oi.Book.Title, oi.Book.CoverImageUrl })
            .Select(g => new
            {
                bookId        = g.Key.BookId,
                title         = g.Key.Title,
                coverImageUrl = g.Key.CoverImageUrl,
                totalSold     = g.Sum(x => x.Quantity),
                totalRevenue  = g.Sum(x => (decimal)x.Quantity * x.UnitPrice)
            })
            .OrderByDescending(x => x.totalSold)
            .Take(count)
            .ToListAsync();

        return Ok(new { success = true, data = topBooks });
    }

    /// <summary>Son siparişler</summary>
    [HttpGet("recent-orders")]
    public async Task<IActionResult> GetRecentOrders([FromQuery] int count = 10)
    {
        var orders = await _uow.Orders.Query()
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .Take(count)
            .Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.UserId,
                o.FinalAmount,
                status    = o.Status.ToString(),
                itemCount = o.OrderItems.Count,
                o.CreatedAt
            })
            .ToListAsync();

        return Ok(new { success = true, data = orders });
    }

    /// <summary>Aylık satış raporu (son 12 ay)</summary>
    [HttpGet("monthly-sales")]
    public async Task<IActionResult> GetMonthlySales()
    {
        var oneYearAgo = DateTime.UtcNow.AddMonths(-12);
        var data = await _uow.Orders.Query()
            .Where(o => o.CreatedAt >= oneYearAgo
                     && o.Status != OrderStatus.Cancelled
                     && o.PaymentStatus == PaymentStatus.Completed)
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
            .Select(g => new
            {
                year         = g.Key.Year,
                month        = g.Key.Month,
                orderCount   = g.Count(),
                totalRevenue = g.Sum(o => o.FinalAmount)
            })
            .OrderBy(x => x.year).ThenBy(x => x.month)
            .ToListAsync();

        return Ok(new { success = true, data });
    }

    /// <summary>Stok uyarısı — stok az olan kitaplar</summary>
    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockBooks([FromQuery] int threshold = 5)
    {
        var books = await _uow.Books.Query()
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.StockQuantity <= threshold)
            .OrderBy(b => b.StockQuantity)
            .Select(b => new
            {
                b.Id,
                b.Title,
                authorName   = b.Author.FirstName + " " + b.Author.LastName,
                categoryName = b.Category.Name,
                b.StockQuantity,
                status = b.Status.ToString()
            })
            .ToListAsync();

        return Ok(new { success = true, data = books });
    }

    /// <summary>Kategori bazlı kitap dağılımı</summary>
    [HttpGet("category-stats")]
    public async Task<IActionResult> GetCategoryStats()
    {
        var stats = await _uow.Categories.Query()
            .Include(c => c.Books)
            .Select(c => new
            {
                c.Id,
                c.Name,
                bookCount   = c.Books.Count(b => !b.IsDeleted),
                activeBooks = c.Books.Count(b => !b.IsDeleted && b.Status == BookStatus.Active)
            })
            .OrderByDescending(x => x.bookCount)
            .ToListAsync();

        return Ok(new { success = true, data = stats });
    }
}
