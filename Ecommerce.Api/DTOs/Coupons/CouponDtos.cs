using System.ComponentModel.DataAnnotations;
using Ecommerce.Api.Models.Enums;
namespace Ecommerce.Api.DTOs.Coupons;
public class CouponDto { public int Id { get; set; } public string Code { get; set; } = ""; public CouponType Type { get; set; } public decimal Value { get; set; } public decimal MinSubtotal { get; set; } public int? UsageLimit { get; set; } public DateTime? ExpiresAt { get; set; } public bool IsActive { get; set; } }
public class CreateCouponDto { [Required] public string Code { get; set; } = ""; [Required] public CouponType Type { get; set; } [Required, Range(0, double.MaxValue)] public decimal Value { get; set; } public decimal MinSubtotal { get; set; } public int? UsageLimit { get; set; } public int? PerUserLimit { get; set; } public DateTime? ExpiresAt { get; set; } }
