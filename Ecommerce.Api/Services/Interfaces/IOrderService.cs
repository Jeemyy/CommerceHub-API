using Ecommerce.Api.DTOs.Common;
using Ecommerce.Api.DTOs.Orders;
using Ecommerce.Api.Models.Enums;
namespace Ecommerce.Api.Services.Interfaces;
public interface IOrderService
{
    Task<OrderDto> CreateFromCartAsync(string userId, CreateOrderDto dto);
    Task<PagedResult<OrderDto>> ListMineAsync(string userId, int page, int pageSize);
    Task<PagedResult<OrderDto>> ListAllAsync(int page, int pageSize);
    Task<OrderDto?> GetAsync(int id, string? userId = null);
    Task<OrderDto?> UpdateStatusAsync(int id, OrderStatus status);
    Task<object?> InvoiceAsync(int id, string? userId = null);
}
