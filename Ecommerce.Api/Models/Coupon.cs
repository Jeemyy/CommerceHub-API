using Ecommerce.Api.Models.Enums;
namespace Ecommerce.Api.Models;
public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public CouponType Type { get; set; }
    public decimal Value { get; set; }
    public decimal MinSubtotal { get; set; }
    public int? UsageLimit { get; set; }
    public int UsageCount { get; set; }
    public int? PerUserLimit { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}
