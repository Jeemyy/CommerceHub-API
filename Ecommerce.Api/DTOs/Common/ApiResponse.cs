namespace Ecommerce.Api.DTOs.Common;
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public static ApiResponse<T> Ok(T data, string msg = "OK") => new() { Success = true, Message = msg, Data = data };
    public static ApiResponse<T> Fail(string msg) => new() { Success = false, Message = msg };
}
public class ApiResponse : ApiResponse<object> {}
public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / Math.Max(1, PageSize));
}
