using Ecommerce.Api.DTOs.Users;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Authorize]
[Route("api/profile")]
public class ProfileController : BaseController
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IAddressService _addresses;
    public ProfileController(UserManager<ApplicationUser> users, IAddressService addresses) { _users = users; _addresses = addresses; }

    [HttpGet]
    public async Task<IActionResult> Me()
    {
        var u = await _users.FindByIdAsync(CurrentUserId);
        if (u == null) return Fail("Not found", 404);
        var roles = await _users.GetRolesAsync(u);
        return Ok(new UserDto { Id = u.Id, Email = u.Email!, FullName = u.FullName, Roles = roles, IsActive = u.IsActive, CreatedAt = u.CreatedAt });
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileDto dto)
    {
        var u = await _users.FindByIdAsync(CurrentUserId);
        if (u == null) return Fail("Not found", 404);
        u.FullName = dto.FullName; u.PhoneNumber = dto.PhoneNumber;
        await _users.UpdateAsync(u);
        return Ok(new { }, "Profile updated");
    }

    [HttpGet("addresses")]
    public async Task<IActionResult> Addresses() => Ok(await _addresses.ListAsync(CurrentUserId));
    [HttpPost("addresses")]
    public async Task<IActionResult> AddAddress(CreateAddressDto dto) => Ok(await _addresses.CreateAsync(CurrentUserId, dto), "Created");
    [HttpPut("addresses/{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, CreateAddressDto dto)
    { var r = await _addresses.UpdateAsync(CurrentUserId, id, dto); return r == null ? Fail("Not found", 404) : Ok(r, "Updated"); }
    [HttpDelete("addresses/{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    { var ok = await _addresses.DeleteAsync(CurrentUserId, id); return ok ? Ok(new { }, "Deleted") : Fail("Not found", 404); }
}
