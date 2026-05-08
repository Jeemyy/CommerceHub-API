using Ecommerce.Api.DTOs.Common;
using Ecommerce.Api.DTOs.Products;
namespace Ecommerce.Api.Services.Interfaces;
public interface IProductService
{
    Task<PagedResult<ProductDto>> ListAsync(ProductQueryDto q);
    Task<ProductDto?> GetAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string? vendorId);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}
