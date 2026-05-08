using Ecommerce.Api.DTOs.Users;
namespace Ecommerce.Api.Services.Interfaces;
public interface IAddressService
{
    Task<List<AddressDto>> ListAsync(string userId);
    Task<AddressDto> CreateAsync(string userId, CreateAddressDto dto);
    Task<AddressDto?> UpdateAsync(string userId, int id, CreateAddressDto dto);
    Task<bool> DeleteAsync(string userId, int id);
}
