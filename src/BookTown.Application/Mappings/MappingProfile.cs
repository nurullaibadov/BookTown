using AutoMapper;
using BookTown.Application.DTOs.Author;
using BookTown.Application.DTOs.Book;
using BookTown.Application.DTOs.Category;
using BookTown.Application.DTOs.Order;
using BookTown.Application.DTOs.User;
using BookTown.Domain.Entities;

namespace BookTown.Application.Mappings;

/// <summary>
/// Domain entity → DTO mappings.
/// AppUser mappings are in Infrastructure (InfrastructureMappingProfile)
/// because AppUser lives in Infrastructure.Identity.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Book
        CreateMap<Book, BookListDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.AuthorName, o => o.MapFrom(s => s.Author != null ? s.Author.FullName : string.Empty));
        CreateMap<Book, BookDetailDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.AuthorName, o => o.MapFrom(s => s.Author != null ? s.Author.FullName : string.Empty));
        CreateMap<CreateBookDto, Book>();
        CreateMap<UpdateBookDto, Book>();

        // Category
        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.ParentCategoryName, o => o.MapFrom(s => s.ParentCategory != null ? s.ParentCategory.Name : null))
            .ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count(b => !b.IsDeleted)))
            .ForMember(d => d.SubCategories, o => o.MapFrom(s => s.SubCategories));
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // Author
        CreateMap<Author, AuthorDto>()
            .ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count(b => !b.IsDeleted)));
        CreateMap<CreateAuthorDto, Author>();
        CreateMap<UpdateAuthorDto, Author>();

        // Order
        CreateMap<Order, OrderListDto>()
            .ForMember(d => d.UserFullName, o => o.Ignore())
            .ForMember(d => d.UserEmail, o => o.Ignore())
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.OrderItems.Count));
        CreateMap<Order, OrderDetailDto>()
            .ForMember(d => d.UserFullName, o => o.Ignore())
            .ForMember(d => d.UserEmail, o => o.Ignore())
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.OrderItems.Count))
            .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book != null ? s.Book.Title : string.Empty))
            .ForMember(d => d.BookCoverUrl, o => o.MapFrom(s => s.Book != null ? s.Book.CoverImageUrl : null));

        // Cart & Wishlist
        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book.Title))
            .ForMember(d => d.CoverImageUrl, o => o.MapFrom(s => s.Book.CoverImageUrl))
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.Book.DiscountPrice ?? s.Book.Price))
            .ForMember(d => d.TotalPrice, o => o.MapFrom(s => (s.Book.DiscountPrice ?? s.Book.Price) * s.Quantity));
        CreateMap<WishlistItem, WishlistItemDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book.Title))
            .ForMember(d => d.CoverImageUrl, o => o.MapFrom(s => s.Book.CoverImageUrl))
            .ForMember(d => d.Price, o => o.MapFrom(s => s.Book.Price))
            .ForMember(d => d.DiscountPrice, o => o.MapFrom(s => s.Book.DiscountPrice))
            .ForMember(d => d.StockQuantity, o => o.MapFrom(s => s.Book.StockQuantity))
            .ForMember(d => d.AddedAt, o => o.MapFrom(s => s.CreatedAt));

        // Review — no AppUser nav on Review in Domain, UserFullName handled in service
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.UserFullName, o => o.Ignore());
    }
}
