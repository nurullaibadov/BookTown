namespace BookTown.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IBookRepository Books { get; }
    ICategoryRepository Categories { get; }
    IAuthorRepository Authors { get; }
    IOrderRepository Orders { get; }
    IReviewRepository Reviews { get; }
    IWishlistRepository Wishlists { get; }
    ICartRepository Carts { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
