using Ecommerce.Api.DTOs.Coupons;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Authorize(Roles = AppRoles.Admin)]
[Route("api/coupons")]
public class CouponsController : BaseController
{
    private readonly ICouponService _svc;
    public CouponsController(ICouponService svc) { _svc = svc; }
    [HttpGet] public async Task<IActionResult> List() => Ok(await _svc.ListAsync());
    [HttpPost] public async Task<IActionResult> Create(CreateCouponDto dto) => Ok(await _svc.CreateAsync(dto), "Created");
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) => await _svc.DeleteAsync(id) ? Ok(new {}, "Deleted") : Fail("Not found", 404);
}
