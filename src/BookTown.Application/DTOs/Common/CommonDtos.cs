namespace BookTown.Application.DTOs.Common;

public class ServiceResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public static ServiceResult Success(string message = "İşlem başarılı.") =>
        new() { IsSuccess = true, Message = message };

    public static ServiceResult Failure(string error) =>
        new() { IsSuccess = false, Errors = new List<string> { error } };

    public static ServiceResult Failure(List<string> errors) =>
        new() { IsSuccess = false, Errors = errors };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; set; }

    public static ServiceResult<T> Success(T data, string message = "İşlem başarılı.") =>
        new() { IsSuccess = true, Data = data, Message = message };

    public new static ServiceResult<T> Failure(string error) =>
        new() { IsSuccess = false, Errors = new List<string> { error } };

    public new static ServiceResult<T> Failure(List<string> errors) =>
        new() { IsSuccess = false, Errors = errors };
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

public class PaginationDto
{
    private int _pageNumber = 1;
    private int _pageSize = 10;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 100 ? 100 : value < 1 ? 10 : value;
    }

    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}
