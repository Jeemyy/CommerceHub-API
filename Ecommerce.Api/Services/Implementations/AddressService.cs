using AutoMapper;
using Ecommerce.Api.Data;
using Ecommerce.Api.DTOs.Users;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Services.Implementations;
public class AddressService : IAddressService
{
    private readonly AppDbContext _ctx;
    private readonly IMapper _map;
    public AddressService(AppDbContext ctx, IMapper map) { _ctx = ctx; _map = map; }
    public async Task<List<AddressDto>> ListAsync(string userId) =>
        (await _ctx.Addresses.Where(a => a.UserId == userId).ToListAsync()).Select(_map.Map<AddressDto>).ToList();
    public async Task<AddressDto> CreateAsync(string userId, CreateAddressDto dto)
    {
        var a = _map.Map<Address>(dto); a.UserId = userId;
        if (a.IsDefault) await ClearDefault(userId);
        _ctx.Addresses.Add(a); await _ctx.SaveChangesAsync();
        return _map.Map<AddressDto>(a);
    }
    public async Task<AddressDto?> UpdateAsync(string userId, int id, CreateAddressDto dto)
    {
        var a = await _ctx.Addresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (a == null) return null;
        if (dto.IsDefault) await ClearDefault(userId);
        _map.Map(dto, a); await _ctx.SaveChangesAsync();
        return _map.Map<AddressDto>(a);
    }
    public async Task<bool> DeleteAsync(string userId, int id)
    {
        var a = await _ctx.Addresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (a == null) return false;
        _ctx.Addresses.Remove(a); await _ctx.SaveChangesAsync(); return true;
    }
    private async Task ClearDefault(string userId)
    {
        var defaults = await _ctx.Addresses.Where(a => a.UserId == userId && a.IsDefault).ToListAsync();
        foreach (var d in defaults) d.IsDefault = false;
    }
}
