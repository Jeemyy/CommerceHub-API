using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Categories;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class CategoryService : ICategoryService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public CategoryService(AppDbContext ctx, IMapper map) { _ctx = ctx; _map = map; }

    public async Task<List<CategoryDto>> GetTreeAsync()
    {
        var all = await _ctx.Categories.AsNoTracking().ToListAsync();
        var dtos = all.Select(c => _map.Map<CategoryDto>(c)).ToList();
        var lookup = dtos.ToDictionary(d => d.Id);
        var roots = new List<CategoryDto>();
        foreach (var d in dtos)
        {
            if (d.ParentId.HasValue && lookup.TryGetValue(d.ParentId.Value, out var parent)) parent.Children.Add(d);
            else roots.Add(d);
        }
        return roots;
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var cat = _map.Map<Category>(dto);
        cat.Slug = Slugify(dto.Name);
        _ctx.Categories.Add(cat);
        await _ctx.SaveChangesAsync();
        return _map.Map<CategoryDto>(cat);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cat = await _ctx.Categories.FindAsync(id);
        if (cat == null) return false;
        _ctx.Categories.Remove(cat);
        await _ctx.SaveChangesAsync();
        return true;
    }

    private static string Slugify(string s) => s.ToLower().Trim().Replace(" ", "-");
}
