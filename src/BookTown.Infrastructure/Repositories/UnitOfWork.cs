using BookTown.Application.Interfaces.Repositories;
using BookTown.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace BookTown.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly BookTownDbContext _context;
    private IDbContextTransaction? _transaction;

    public IBookRepository Books { get; }
    public ICategoryRepository Categories { get; }
    public IAuthorRepository Authors { get; }
    public IOrderRepository Orders { get; }
    public IReviewRepository Reviews { get; }
    public IWishlistRepository Wishlists { get; }
    public ICartRepository Carts { get; }

    public UnitOfWork(BookTownDbContext context)
    {
        _context = context;
        Books = new BookRepository(context);
        Categories = new CategoryRepository(context);
        Authors = new AuthorRepository(context);
        Orders = new OrderRepository(context);
        Reviews = new ReviewRepository(context);
        Wishlists = new WishlistRepository(context);
        Carts = new CartRepository(context);
    }

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => _transaction = await _context.Database.BeginTransactionAsync();

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
