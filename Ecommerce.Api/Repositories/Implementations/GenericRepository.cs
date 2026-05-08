using Ecommerce.Api.Data;
using Ecommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Ecommerce.Api.Repositories.Implementations;
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;
    public GenericRepository(AppDbContext ctx) { _ctx = ctx; _set = ctx.Set<T>(); }
    public IQueryable<T> Query() => _set.AsQueryable();
    public async Task<T?> GetByIdAsync(object id) => await _set.FindAsync(id);
    public async Task<List<T>> GetAllAsync() => await _set.ToListAsync();
    public async Task AddAsync(T entity) => await _set.AddAsync(entity);
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
    public Task<int> SaveAsync() => _ctx.SaveChangesAsync();
}
