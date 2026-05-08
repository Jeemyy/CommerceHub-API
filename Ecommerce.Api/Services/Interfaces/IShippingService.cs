using Ecommerce.Api.Models;
namespace Ecommerce.Api.Services.Interfaces;
public interface IShippingService { Task<List<ShippingMethod>> ListAsync(); Task<ShippingMethod?> GetAsync(int id); }
