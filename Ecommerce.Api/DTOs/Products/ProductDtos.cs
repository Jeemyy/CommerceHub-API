using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Api.DTOs.Products;
public class ProductImageDto { public int Id { get; set; } public string Url { get; set; } = ""; public bool IsPrimary { get; set; } }
public class ProductVariantDto { public int Id { get; set; } public string Sku { get; set; } = ""; public string? Size { get; set; } public string? Color { get; set; } public decimal PriceModifier { get; set; } public int Stock { get; set; } }
public class ProductDto { public int Id { get; set; } public string Name { get; set; } = ""; public string Slug { get; set; } = ""; public string Description { get; set; } = ""; public decimal Price { get; set; } public int Stock { get; set; } public double Rating { get; set; } public int CategoryId { get; set; } public string? CategoryName { get; set; } public string? VendorId { get; set; } public List<ProductImageDto> Images { get; set; } = new(); public List<ProductVariantDto> Variants { get; set; } = new(); }
public class CreateProductDto
{
    [Required] public string Name { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    [Required] public int CategoryId { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public List<ProductVariantDto> Variants { get; set; } = new();
}
public class UpdateProductDto : CreateProductDto { public bool IsActive { get; set; } = true; }
public class ProductQueryDto { public string? Search { get; set; } public int? CategoryId { get; set; } public decimal? MinPrice { get; set; } public decimal? MaxPrice { get; set; } public double? MinRating { get; set; } public string? Sort { get; set; } public int Page { get; set; } = 1; public int PageSize { get; set; } = 20; }
