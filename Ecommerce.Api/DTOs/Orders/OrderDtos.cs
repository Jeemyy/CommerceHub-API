using System.ComponentModel.DataAnnotations;
using Ecommerce.Api.Models.Enums;
namespace Ecommerce.Api.DTOs.Orders;
public class OrderItemDto { public int ProductId { get; set; } public string ProductName { get; set; } = ""; public int Quantity { get; set; } public decimal UnitPrice { get; set; } public decimal Subtotal { get; set; } }
public class OrderDto { public int Id { get; set; } public string OrderNumber { get; set; } = ""; public string Status { get; set; } = ""; public decimal Subtotal { get; set; } public decimal ShippingCost { get; set; } public decimal Discount { get; set; } public decimal Total { get; set; } public DateTime CreatedAt { get; set; } public List<OrderItemDto> Items { get; set; } = new(); public string? PaymentStatus { get; set; } }
public class CreateOrderDto { [Required] public int ShippingAddressId { get; set; } [Required] public int ShippingMethodId { get; set; } public string? CouponCode { get; set; } public string PaymentProvider { get; set; } = "mock"; }
public class UpdateOrderStatusDto { [Required] public OrderStatus Status { get; set; } }
