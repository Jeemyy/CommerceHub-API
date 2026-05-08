using System.Security.Claims;
using Ecommerce.Api.DTOs.Common;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    protected IActionResult Ok<T>(T data, string msg = "OK") => base.Ok(ApiResponse<T>.Ok(data, msg));
    protected IActionResult Fail(string msg, int status = 400) => StatusCode(status, ApiResponse<object>.Fail(msg));
}
