namespace BookTown.Domain.Entities;

/// <summary>
/// Domain katmanında kullanıcı için hafif bir marker.
/// Gerçek AppUser sınıfı Infrastructure katmanında IdentityUser'dan türer.
/// Navigation property'ler Infrastructure tarafında yönetilir.
/// </summary>
public interface IAppUser
{
    string Id { get; }
    string? Email { get; }
    string FirstName { get; set; }
    string LastName { get; set; }
    bool IsActive { get; set; }
}
