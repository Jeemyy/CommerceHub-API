using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace Ecommerce.Api.Controllers;
[Route("api/shipping-methods")]
public class ShippingController : BaseController
{
    private readonly IShippingService _svc;
    public ShippingController(IShippingService svc) { _svc = svc; }
    [HttpGet] public async Task<IActionResult> List() => Ok(await _svc.ListAsync());
}
