using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Api.DTOs.Categories;
public class CategoryDto { public int Id { get; set; } public string Name { get; set; } = ""; public string Slug { get; set; } = ""; public string? Description { get; set; } public int? ParentId { get; set; } public List<CategoryDto> Children { get; set; } = new(); }
public class CreateCategoryDto { [Required] public string Name { get; set; } = ""; public string? Description { get; set; } public int? ParentId { get; set; } }
