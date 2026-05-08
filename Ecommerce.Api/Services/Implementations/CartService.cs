using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Cart;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class CartService : ICartService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public CartService(AppDbContext ctx, IMapper map) { _ctx = ctx; _map = map; }

    private async Task<Cart> EnsureCartAsync(string userId)
    {
        var cart = await _ctx.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            _ctx.Carts.Add(cart);
            await _ctx.SaveChangesAsync();
        }
        return cart;
    }

    public async Task<CartDto> GetAsync(string userId) => _map.Map<CartDto>(await EnsureCartAsync(userId));

    public async Task<CartDto> AddItemAsync(string userId, AddToCartDto dto)
    {
        var cart = await EnsureCartAsync(userId);
        var product = await _ctx.Products.FindAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found");
        if (product.Stock < dto.Quantity) throw new InvalidOperationException("Insufficient stock");
        var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId && i.VariantId == dto.VariantId);
        if (existing != null) existing.Quantity += dto.Quantity;
        else cart.Items.Add(new CartItem { ProductId = product.Id, VariantId = dto.VariantId, Quantity = dto.Quantity, UnitPrice = product.Price });
        await _ctx.SaveChangesAsync();
        return await GetAsync(userId);
    }

    public async Task<CartDto> UpdateItemAsync(string userId, int itemId, int quantity)
    {
        var cart = await EnsureCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId) ?? throw new KeyNotFoundException("Item not found");
        item.Quantity = quantity;
        await _ctx.SaveChangesAsync();
        return await GetAsync(userId);
    }

    public async Task<CartDto> RemoveItemAsync(string userId, int itemId)
    {
        var cart = await EnsureCartAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null) { _ctx.CartItems.Remove(item); await _ctx.SaveChangesAsync(); }
        return await GetAsync(userId);
    }

    public async Task ClearAsync(string userId)
    {
        var cart = await EnsureCartAsync(userId);
        _ctx.CartItems.RemoveRange(cart.Items);
        await _ctx.SaveChangesAsync();
    }
}
