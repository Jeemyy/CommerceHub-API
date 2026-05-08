using Ecommerce.Api.Models;
namespace Ecommerce.Api.Repositories.Interfaces;
public interface IProductRepository : IGenericRepository<Product>
{
    Task<Product?> GetWithDetailsAsync(int id);
}
