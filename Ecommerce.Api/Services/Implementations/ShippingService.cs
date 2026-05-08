using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Ecommerce.Api.Services.Implementations;
public class ShippingService : IShippingService
{
    private readonly AppDbContext _ctx;
    public ShippingService(AppDbContext ctx) { _ctx = ctx; }
    public Task<List<ShippingMethod>> ListAsync() => _ctx.ShippingMethods.Where(m => m.IsActive).ToListAsync();
    public Task<ShippingMethod?> GetAsync(int id) => _ctx.ShippingMethods.FirstOrDefaultAsync(m => m.Id == id);
}
