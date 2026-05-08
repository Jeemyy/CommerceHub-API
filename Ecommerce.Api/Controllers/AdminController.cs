using Ecommerce.Api.DTOs.Common;
using Ecommerce.Api.DTOs.Orders;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Controllers;
[Authorize(Roles = AppRoles.Admin)]
[Route("api/admin")]
public class AdminController : BaseController
{
    private readonly IDashboardService _dash;
    private readonly IOrderService _orders;
    private readonly UserManager<ApplicationUser> _users;
    public AdminController(IDashboardService dash, IOrderService orders, UserManager<ApplicationUser> users)
    { _dash = dash; _orders = orders; _users = users; }

    [HttpGet("dashboard")] public async Task<IActionResult> Dashboard() => Ok(await _dash.GetStatsAsync());

    [HttpGet("orders")]
    public async Task<IActionResult> AllOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await _orders.ListAllAsync(page, pageSize));

    [HttpPut("orders/{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
    { var r = await _orders.UpdateStatusAsync(id, dto.Status); return r == null ? Fail("Not found", 404) : Ok(r, "Updated"); }

    [HttpGet("users")]
    public async Task<IActionResult> Users([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var total = await _users.Users.CountAsync();
        var items = await _users.Users.OrderByDescending(u => u.CreatedAt).Skip((page-1)*pageSize).Take(pageSize)
            .Select(u => new { u.Id, u.Email, u.FullName, u.IsActive, u.CreatedAt }).ToListAsync();
        return Ok(new PagedResult<object> { Items = items, Page = page, PageSize = pageSize, TotalItems = total });
    }
}
