using BookTown.Domain.Entities;

namespace BookTown.Application.Interfaces.Repositories;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<IEnumerable<Book>> GetBooksWithDetailsAsync();
    Task<Book?> GetBookWithDetailsAsync(int id);
    Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId);
    Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId);
    Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
    Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count = 10);
    Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);
}

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IEnumerable<Category>> GetCategoriesWithBooksAsync();
    Task<Category?> GetCategoryWithSubCategoriesAsync(int id);
    Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
}

public interface IAuthorRepository : IGenericRepository<Author>
{
    Task<IEnumerable<Author>> GetAuthorsWithBooksAsync();
    Task<Author?> GetAuthorWithBooksAsync(int id);
}

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId);
    Task<Order?> GetOrderWithDetailsAsync(int id);
    Task<Order?> GetOrderByNumberAsync(string orderNumber);
    Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync();
}

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<IEnumerable<Review>> GetReviewsByBookAsync(int bookId);
    Task<IEnumerable<Review>> GetPendingReviewsAsync();
}

public interface IWishlistRepository : IGenericRepository<WishlistItem>
{
    Task<IEnumerable<WishlistItem>> GetWishlistByUserAsync(string userId);
    Task<WishlistItem?> GetWishlistItemAsync(string userId, int bookId);
}

public interface ICartRepository : IGenericRepository<CartItem>
{
    Task<IEnumerable<CartItem>> GetCartByUserAsync(string userId);
    Task<CartItem?> GetCartItemAsync(string userId, int bookId);
    Task ClearCartAsync(string userId);
}
