using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Common;
using Ecommerce.Api.DTOs.Products;
using Ecommerce.Api.Models;
using Ecommerce.Api.Repositories.Interfaces;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public ProductService(IProductRepository repo, AppDbContext ctx, IMapper map) { _repo = repo; _ctx = ctx; _map = map; }

    public async Task<PagedResult<ProductDto>> ListAsync(ProductQueryDto q)
    {
        var query = _repo.Query().Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants).Where(p => p.IsActive);
        if (!string.IsNullOrWhiteSpace(q.Search)) query = query.Where(p => p.Name.Contains(q.Search) || p.Description.Contains(q.Search));
        if (q.CategoryId.HasValue) query = query.Where(p => p.CategoryId == q.CategoryId);
        if (q.MinPrice.HasValue) query = query.Where(p => p.Price >= q.MinPrice);
        if (q.MaxPrice.HasValue) query = query.Where(p => p.Price <= q.MaxPrice);
        if (q.MinRating.HasValue) query = query.Where(p => p.Rating >= q.MinRating);

        query = q.Sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "newest" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize).ToListAsync();
        return new PagedResult<ProductDto> { Items = items.Select(_map.Map<ProductDto>), Page = q.Page, PageSize = q.PageSize, TotalItems = total };
    }

    public async Task<ProductDto?> GetAsync(int id)
    {
        var p = await _repo.GetWithDetailsAsync(id);
        return p == null ? null : _map.Map<ProductDto>(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string? vendorId)
    {
        var p = _map.Map<Product>(dto);
        p.VendorId = vendorId;
        p.Slug = dto.Name.ToLower().Replace(" ", "-") + "-" + Guid.NewGuid().ToString("N")[..6];
        p.Images = dto.ImageUrls.Select((u, i) => new ProductImage { Url = u, IsPrimary = i == 0 }).ToList();
        p.Variants = dto.Variants.Select(v => new ProductVariant { Sku = v.Sku, Size = v.Size, Color = v.Color, PriceModifier = v.PriceModifier, Stock = v.Stock }).ToList();
        await _repo.AddAsync(p);
        await _repo.SaveAsync();
        return _map.Map<ProductDto>(p);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var p = await _repo.GetWithDetailsAsync(id);
        if (p == null) return null;
        p.Name = dto.Name; p.Description = dto.Description; p.Price = dto.Price; p.Stock = dto.Stock;
        p.CategoryId = dto.CategoryId; p.IsActive = dto.IsActive;
        await _repo.SaveAsync();
        return _map.Map<ProductDto>(p);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return false;
        _repo.Remove(p);
        await _repo.SaveAsync();
        return true;
    }
}
