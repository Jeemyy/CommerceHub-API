using Ecommerce.Api.DTOs.Orders;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Authorize]
[Route("api/orders")]
public class OrdersController : BaseController
{
    private readonly IOrderService _svc;
    public OrdersController(IOrderService svc) { _svc = svc; }
    [HttpPost] public async Task<IActionResult> Create(CreateOrderDto dto) => Ok(await _svc.CreateFromCartAsync(CurrentUserId, dto), "Order created");
    [HttpGet] public async Task<IActionResult> Mine([FromQuery] int page = 1, [FromQuery] int pageSize = 20) => Ok(await _svc.ListMineAsync(CurrentUserId, page, pageSize));
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id)
    { var o = await _svc.GetAsync(id, CurrentUserId); return o == null ? Fail("Not found", 404) : Ok(o); }
    [HttpGet("{id:int}/invoice")] public async Task<IActionResult> Invoice(int id)
    { var inv = await _svc.InvoiceAsync(id, CurrentUserId); return inv == null ? Fail("Not found", 404) : Ok(inv); }
}
