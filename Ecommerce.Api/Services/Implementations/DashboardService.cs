using Ecommerce.Api.Data;
using Ecommerce.Api.Models.Enums;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Ecommerce.Api.Services.Implementations;
public class DashboardService : IDashboardService
{
    private readonly AppDbContext _ctx;
    public DashboardService(AppDbContext ctx) { _ctx = ctx; }
    public async Task<object> GetStatsAsync()
    {
        var totalUsers = await _ctx.Users.CountAsync();
        var totalProducts = await _ctx.Products.CountAsync();
        var totalOrders = await _ctx.Orders.CountAsync();
        var revenue = await _ctx.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.Total) ?? 0;
        var pending = await _ctx.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
        var processing = await _ctx.Orders.CountAsync(o => o.Status == OrderStatus.Processing);
        return new { totalUsers, totalProducts, totalOrders, revenue, ordersByStatus = new { pending, processing } };
    }
}
