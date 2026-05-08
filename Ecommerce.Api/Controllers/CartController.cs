using Ecommerce.Api.DTOs.Cart;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Authorize]
[Route("api/cart")]
public class CartController : BaseController
{
    private readonly ICartService _svc;
    public CartController(ICartService svc) { _svc = svc; }
    [HttpGet] public async Task<IActionResult> Get() => Ok(await _svc.GetAsync(CurrentUserId));
    [HttpPost("items")] public async Task<IActionResult> Add(AddToCartDto dto) => Ok(await _svc.AddItemAsync(CurrentUserId, dto), "Added");
    [HttpPut("items/{id:int}")] public async Task<IActionResult> Update(int id, UpdateCartItemDto dto) => Ok(await _svc.UpdateItemAsync(CurrentUserId, id, dto.Quantity), "Updated");
    [HttpDelete("items/{id:int}")] public async Task<IActionResult> Remove(int id) => Ok(await _svc.RemoveItemAsync(CurrentUserId, id), "Removed");
    [HttpDelete] public async Task<IActionResult> Clear() { await _svc.ClearAsync(CurrentUserId); return Ok(new {}, "Cleared"); }
}
