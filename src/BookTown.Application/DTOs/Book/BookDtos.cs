using BookTown.Application.DTOs.Common;
using BookTown.Domain.Enums;

namespace BookTown.Application.DTOs.Book;

public class BookListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public string? CoverImageUrl { get; set; }
    public int StockQuantity { get; set; }
    public double Rating { get; set; }
    public int RatingCount { get; set; }
    public BookStatus Status { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class BookDetailDto : BookListDto
{
    public string Description { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public string Language { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public string Publisher { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int AuthorId { get; set; }
}

public class CreateBookDto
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
    public int CategoryId { get; set; }
    public int AuthorId { get; set; }
}

public class UpdateBookDto : CreateBookDto
{
    public BookStatus Status { get; set; }
}

public class BookFilterDto : PaginationDto
{
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public BookStatus? Status { get; set; }
    public string? Language { get; set; }
}
