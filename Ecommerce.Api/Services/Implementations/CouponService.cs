using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Coupons;
using Ecommerce.Api.Models;
using Ecommerce.Api.Models.Enums;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class CouponService : ICouponService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public CouponService(AppDbContext ctx, IMapper map) { _ctx = ctx; _map = map; }

    public async Task<List<CouponDto>> ListAsync() => (await _ctx.Coupons.ToListAsync()).Select(_map.Map<CouponDto>).ToList();

    public async Task<CouponDto> CreateAsync(CreateCouponDto dto)
    {
        var c = _map.Map<Coupon>(dto);
        _ctx.Coupons.Add(c);
        await _ctx.SaveChangesAsync();
        return _map.Map<CouponDto>(c);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var c = await _ctx.Coupons.FindAsync(id);
        if (c == null) return false;
        _ctx.Coupons.Remove(c); await _ctx.SaveChangesAsync(); return true;
    }

    public async Task<(bool, string, Coupon?, decimal)> ValidateAsync(string code, decimal subtotal, string userId)
    {
        var c = await _ctx.Coupons.FirstOrDefaultAsync(x => x.Code == code && x.IsActive);
        if (c == null) return (false, "Invalid coupon", null, 0);
        if (c.ExpiresAt.HasValue && c.ExpiresAt < DateTime.UtcNow) return (false, "Coupon expired", null, 0);
        if (c.UsageLimit.HasValue && c.UsageCount >= c.UsageLimit) return (false, "Coupon usage limit reached", null, 0);
        if (subtotal < c.MinSubtotal) return (false, $"Minimum subtotal is {c.MinSubtotal:C}", null, 0);
        if (c.PerUserLimit.HasValue)
        {
            var used = await _ctx.Orders.CountAsync(o => o.UserId == userId && o.CouponId == c.Id);
            if (used >= c.PerUserLimit) return (false, "Per-user limit reached", null, 0);
        }
        var discount = c.Type == CouponType.Percentage ? Math.Round(subtotal * c.Value / 100m, 2) : c.Value;
        if (discount > subtotal) discount = subtotal;
        return (true, "OK", c, discount);
    }
}
