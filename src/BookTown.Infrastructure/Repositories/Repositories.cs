using BookTown.Application.Interfaces.Repositories;
using BookTown.Domain.Entities;
using BookTown.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookTown.Infrastructure.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<Book>> GetBooksWithDetailsAsync()
        => await _dbSet.Include(b => b.Category).Include(b => b.Author).ToListAsync();

    public async Task<Book?> GetBookWithDetailsAsync(int id)
        => await _dbSet
            .Include(b => b.Category)
            .Include(b => b.Author)
            .Include(b => b.Reviews.Where(r => r.IsApproved))
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Book>> GetBooksByCategoryAsync(int categoryId)
        => await _dbSet.Include(b => b.Author).Where(b => b.CategoryId == categoryId).ToListAsync();

    public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId)
        => await _dbSet.Include(b => b.Category).Where(b => b.AuthorId == authorId).ToListAsync();

    public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        => await _dbSet
            .Include(b => b.Category)
            .Include(b => b.Author)
            .Where(b => b.Title.Contains(searchTerm) ||
                        b.ISBN.Contains(searchTerm) ||
                        b.Author.FirstName.Contains(searchTerm) ||
                        b.Author.LastName.Contains(searchTerm) ||
                        b.Publisher.Contains(searchTerm))
            .ToListAsync();

    public async Task<IEnumerable<Book>> GetFeaturedBooksAsync(int count = 10)
        => await _dbSet
            .Include(b => b.Category)
            .Include(b => b.Author)
            .OrderByDescending(b => b.Rating)
            .Take(count)
            .ToListAsync();

    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
    {
        var query = _dbSet.Where(b => b.ISBN == isbn);
        if (excludeId.HasValue) query = query.Where(b => b.Id != excludeId.Value);
        return await query.AnyAsync();
    }
}

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetCategoriesWithBooksAsync()
        => await _dbSet.Include(c => c.Books).Include(c => c.SubCategories).ToListAsync();

    public async Task<Category?> GetCategoryWithSubCategoriesAsync(int id)
        => await _dbSet
            .Include(c => c.SubCategories)
            .Include(c => c.ParentCategory)
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
    {
        var query = _dbSet.Where(c => c.Slug == slug);
        if (excludeId.HasValue) query = query.Where(c => c.Id != excludeId.Value);
        return await query.AnyAsync();
    }
}

public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
{
    public AuthorRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<Author>> GetAuthorsWithBooksAsync()
        => await _dbSet.Include(a => a.Books).ToListAsync();

    public async Task<Author?> GetAuthorWithBooksAsync(int id)
        => await _dbSet
            .Include(a => a.Books).ThenInclude(b => b.Category)
            .FirstOrDefaultAsync(a => a.Id == id);
}

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetOrdersByUserAsync(string userId)
        => await _dbSet
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

    public async Task<Order?> GetOrderWithDetailsAsync(int id)
        => await _dbSet
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order?> GetOrderByNumberAsync(string orderNumber)
        => await _dbSet
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    public async Task<IEnumerable<Order>> GetAllOrdersWithDetailsAsync()
        => await _dbSet
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
}

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<Review>> GetReviewsByBookAsync(int bookId)
        => await _dbSet
            .Where(r => r.BookId == bookId && r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Review>> GetPendingReviewsAsync()
        => await _dbSet
            .Include(r => r.Book)
            .Where(r => !r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
}

public class WishlistRepository : GenericRepository<WishlistItem>, IWishlistRepository
{
    public WishlistRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<WishlistItem>> GetWishlistByUserAsync(string userId)
        => await _dbSet
            .Include(w => w.Book).ThenInclude(b => b.Author)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync();

    public async Task<WishlistItem?> GetWishlistItemAsync(string userId, int bookId)
        => await _dbSet.FirstOrDefaultAsync(w => w.UserId == userId && w.BookId == bookId);
}

public class CartRepository : GenericRepository<CartItem>, ICartRepository
{
    public CartRepository(BookTownDbContext context) : base(context) { }

    public async Task<IEnumerable<CartItem>> GetCartByUserAsync(string userId)
        => await _dbSet
            .Include(c => c.Book).ThenInclude(b => b.Author)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<CartItem?> GetCartItemAsync(string userId, int bookId)
        => await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == bookId);

    public async Task ClearCartAsync(string userId)
    {
        var items = await _dbSet.Where(c => c.UserId == userId).ToListAsync();
        _context.Set<CartItem>().RemoveRange(items);
    }
}
