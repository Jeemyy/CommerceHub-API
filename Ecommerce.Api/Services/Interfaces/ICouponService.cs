using Ecommerce.Api.DTOs.Coupons;
using Ecommerce.Api.Models;
namespace Ecommerce.Api.Services.Interfaces;
public interface ICouponService
{
    Task<List<CouponDto>> ListAsync();
    Task<CouponDto> CreateAsync(CreateCouponDto dto);
    Task<bool> DeleteAsync(int id);
    Task<(bool ok, string msg, Coupon? coupon, decimal discount)> ValidateAsync(string code, decimal subtotal, string userId);
}
