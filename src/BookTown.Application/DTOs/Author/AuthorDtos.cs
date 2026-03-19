namespace BookTown.Application.DTOs.Author;

public class AuthorDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Nationality { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool IsActive { get; set; }
    public int BookCount { get; set; }
}

public class CreateAuthorDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Nationality { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateAuthorDto : CreateAuthorDto { }
