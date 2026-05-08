using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Api.DTOs.Cart;
public class CartItemDto { public int Id { get; set; } public int ProductId { get; set; } public string ProductName { get; set; } = ""; public int? VariantId { get; set; } public int Quantity { get; set; } public decimal UnitPrice { get; set; } public decimal LineTotal => UnitPrice * Quantity; }
public class CartDto { public int Id { get; set; } public List<CartItemDto> Items { get; set; } = new(); public decimal Subtotal => Items.Sum(i => i.LineTotal); }
public class AddToCartDto { [Required] public int ProductId { get; set; } public int? VariantId { get; set; } [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1; }
public class UpdateCartItemDto { [Range(1, int.MaxValue)] public int Quantity { get; set; } }
