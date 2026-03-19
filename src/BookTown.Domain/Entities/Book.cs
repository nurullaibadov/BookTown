using BookTown.Domain.Common;
using BookTown.Domain.Enums;

namespace BookTown.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int StockQuantity { get; set; }
    public string? CoverImageUrl { get; set; }
    public int PageCount { get; set; }
    public string Language { get; set; } = "Turkish";
    public DateTime PublishedDate { get; set; }
    public string Publisher { get; set; } = string.Empty;
    public double Rating { get; set; } = 0;
    public int RatingCount { get; set; } = 0;
    public BookStatus Status { get; set; } = BookStatus.Active;

    // FK
    public int CategoryId { get; set; }
    public int AuthorId { get; set; }

    // Navigation
    public Category Category { get; set; } = null!;
    public Author Author { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
