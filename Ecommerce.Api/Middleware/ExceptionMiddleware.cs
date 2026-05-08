using System.Net;
using System.Text.Json;
using Ecommerce.Api.DTOs.Common;
namespace Ecommerce.Api.Middleware;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _log;
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log) { _next = next; _log = log; }
    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (KeyNotFoundException ex) { await Write(ctx, HttpStatusCode.NotFound, ex.Message); }
        catch (UnauthorizedAccessException ex) { await Write(ctx, HttpStatusCode.Forbidden, ex.Message); }
        catch (InvalidOperationException ex) { await Write(ctx, HttpStatusCode.BadRequest, ex.Message); }
        catch (Exception ex) { _log.LogError(ex, "Unhandled"); await Write(ctx, HttpStatusCode.InternalServerError, "Server error"); }
    }
    private static Task Write(HttpContext ctx, HttpStatusCode code, string msg)
    {
        ctx.Response.StatusCode = (int)code;
        ctx.Response.ContentType = "application/json";
        var body = JsonSerializer.Serialize(ApiResponse<object>.Fail(msg), new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        return ctx.Response.WriteAsync(body);
    }
}
