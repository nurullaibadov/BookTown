using BookTown.Domain.Common;

namespace BookTown.Domain.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Nationality { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
