using Ecommerce.Api.DTOs.Products;
namespace Ecommerce.Api.Services.Interfaces;
public interface IWishlistService
{
    Task<List<ProductDto>> GetAsync(string userId);
    Task AddAsync(string userId, int productId);
    Task RemoveAsync(string userId, int productId);
}
