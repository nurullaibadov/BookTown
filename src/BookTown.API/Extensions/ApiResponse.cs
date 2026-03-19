namespace BookTown.API.Extensions;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
    public int StatusCode { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "İşlem başarılı.")
        => new() { Success = true, Data = data, Message = message, StatusCode = 200 };

    public static ApiResponse<T> Created(T data, string message = "Kayıt oluşturuldu.")
        => new() { Success = true, Data = data, Message = message, StatusCode = 201 };

    public static ApiResponse<T> Fail(string error, int statusCode = 400)
        => new() { Success = false, Errors = new List<string> { error }, StatusCode = statusCode };

    public static ApiResponse<T> Fail(List<string> errors, int statusCode = 400)
        => new() { Success = false, Errors = errors, StatusCode = statusCode };
}

public class ApiResponse : ApiResponse<object>
{
    public new static ApiResponse Ok(string message = "İşlem başarılı.")
        => new() { Success = true, Message = message, StatusCode = 200 };

    public new static ApiResponse Fail(string error, int statusCode = 400)
        => new() { Success = false, Errors = new List<string> { error }, StatusCode = statusCode };
}
