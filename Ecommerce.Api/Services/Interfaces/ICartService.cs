using Ecommerce.Api.DTOs.Cart;
namespace Ecommerce.Api.Services.Interfaces;
public interface ICartService
{
    Task<CartDto> GetAsync(string userId);
    Task<CartDto> AddItemAsync(string userId, AddToCartDto dto);
    Task<CartDto> UpdateItemAsync(string userId, int itemId, int quantity);
    Task<CartDto> RemoveItemAsync(string userId, int itemId);
    Task ClearAsync(string userId);
}
