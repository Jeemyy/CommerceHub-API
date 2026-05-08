using Ecommerce.Api.DTOs.Categories;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Route("api/categories")]
public class CategoriesController : BaseController
{
    private readonly ICategoryService _svc;
    public CategoriesController(ICategoryService svc) { _svc = svc; }

    [HttpGet] public async Task<IActionResult> List() => Ok(await _svc.GetTreeAsync());

    [Authorize(Roles = AppRoles.Admin)]
    [HttpPost] public async Task<IActionResult> Create(CreateCategoryDto dto) => Ok(await _svc.CreateAsync(dto), "Created");

    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => await _svc.DeleteAsync(id) ? Ok(new {}, "Deleted") : Fail("Not found", 404);
}
