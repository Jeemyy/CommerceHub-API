using Ecommerce.Api.Data;
using Ecommerce.Api.Models;
using Ecommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Ecommerce.Api.Repositories.Implementations;
public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext ctx) : base(ctx) {}
    public Task<Product?> GetWithDetailsAsync(int id) =>
        _set.Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants).FirstOrDefaultAsync(p => p.Id == id);
}
