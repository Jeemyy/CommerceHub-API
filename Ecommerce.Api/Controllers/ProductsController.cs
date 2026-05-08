using Ecommerce.Api.DTOs.Products;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Route("api/products")]
public class ProductsController : BaseController
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc) { _svc = svc; }

    [HttpGet] public async Task<IActionResult> List([FromQuery] ProductQueryDto q) => Ok(await _svc.ListAsync(q));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    { var p = await _svc.GetAsync(id); return p == null ? Fail("Not found", 404) : Ok(p); }

    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Vendor}")]
    [HttpPost] public async Task<IActionResult> Create(CreateProductDto dto) => Ok(await _svc.CreateAsync(dto, CurrentUserId), "Created");

    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Vendor}")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    { var p = await _svc.UpdateAsync(id, dto); return p == null ? Fail("Not found", 404) : Ok(p, "Updated"); }

    [Authorize(Roles = AppRoles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => await _svc.DeleteAsync(id) ? Ok(new {}, "Deleted") : Fail("Not found", 404);
}
