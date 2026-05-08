using Ecommerce.Api.DTOs.Categories;
namespace Ecommerce.Api.Services.Interfaces;
public interface ICategoryService
{
    Task<List<CategoryDto>> GetTreeAsync();
    Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
    Task<bool> DeleteAsync(int id);
}
