using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Authorize]
[Route("api/wishlist")]
public class WishlistController : BaseController
{
    private readonly IWishlistService _svc;
    public WishlistController(IWishlistService svc) { _svc = svc; }
    [HttpGet] public async Task<IActionResult> Get() => Ok(await _svc.GetAsync(CurrentUserId));
    [HttpPost("{productId:int}")] public async Task<IActionResult> Add(int productId) { await _svc.AddAsync(CurrentUserId, productId); return Ok(new {}, "Added"); }
    [HttpDelete("{productId:int}")] public async Task<IActionResult> Remove(int productId) { await _svc.RemoveAsync(CurrentUserId, productId); return Ok(new {}, "Removed"); }
}
