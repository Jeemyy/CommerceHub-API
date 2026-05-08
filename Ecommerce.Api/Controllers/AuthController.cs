using Ecommerce.Api.DTOs.Auth;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;
[Route("api/auth")]
public class AuthController : BaseController
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) { _auth = auth; }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    { var (ok, m, d) = await _auth.RegisterAsync(dto); return ok ? Ok(d!, m) : Fail(m); }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    { var (ok, m, d) = await _auth.LoginAsync(dto); return ok ? Ok(d!, m) : Fail(m, 401); }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() => Ok(new { }, "Logged out (discard token client-side)");

    [HttpPost("forgot-password")]
    public async Task<IActionResult> Forgot(ForgotPasswordDto dto)
    { var (ok, m) = await _auth.ForgotPasswordAsync(dto); return ok ? Ok(new { }, m) : Fail(m); }

    [HttpPost("reset-password")]
    public async Task<IActionResult> Reset(ResetPasswordDto dto)
    { var (ok, m) = await _auth.ResetPasswordAsync(dto); return ok ? Ok(new { }, m) : Fail(m); }

    [HttpPost("send-verification")]
    public async Task<IActionResult> SendVerify([FromQuery] string email)
    { var (ok, m) = await _auth.SendEmailConfirmationAsync(email); return ok ? Ok(new { }, m) : Fail(m); }

    [HttpPost("verify-email")]
    public async Task<IActionResult> Verify(VerifyEmailDto dto)
    { var (ok, m) = await _auth.ConfirmEmailAsync(dto); return ok ? Ok(new { }, m) : Fail(m); }
}
