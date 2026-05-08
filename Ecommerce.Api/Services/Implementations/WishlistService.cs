using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Products;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class WishlistService : IWishlistService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public WishlistService(AppDbContext ctx, IMapper map) { _ctx = ctx; _map = map; }

    public async Task<List<ProductDto>> GetAsync(string userId) =>
        (await _ctx.WishlistItems.Where(w => w.UserId == userId)
            .Include(w => w.Product).ThenInclude(p => p!.Images)
            .Include(w => w.Product).ThenInclude(p => p!.Category)
            .Select(w => w.Product!).ToListAsync()).Select(_map.Map<ProductDto>).ToList();

    public async Task AddAsync(string userId, int productId)
    {
        if (await _ctx.WishlistItems.AnyAsync(w => w.UserId == userId && w.ProductId == productId)) return;
        _ctx.WishlistItems.Add(new WishlistItem { UserId = userId, ProductId = productId });
        await _ctx.SaveChangesAsync();
    }

    public async Task RemoveAsync(string userId, int productId)
    {
        var w = await _ctx.WishlistItems.FirstOrDefaultAsync(x => x.UserId == userId && x.ProductId == productId);
        if (w != null) { _ctx.WishlistItems.Remove(w); await _ctx.SaveChangesAsync(); }
    }
}
