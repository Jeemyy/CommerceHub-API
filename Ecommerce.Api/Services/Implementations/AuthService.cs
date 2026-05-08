using Ecommerce.Api.DTOs.Auth;
using Ecommerce.Api.Models;
using Ecommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce.Api.Services.Implementations;
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly ITokenService _tokens;
    private readonly IEmailService _email;
    public AuthService(UserManager<ApplicationUser> users, ITokenService tokens, IEmailService email)
    { _users = users; _tokens = tokens; _email = email; }

    public async Task<(bool, string, AuthResponseDto?)> RegisterAsync(RegisterDto dto)
    {
        if (await _users.FindByEmailAsync(dto.Email) != null) return (false, "Email already registered", null);
        var user = new ApplicationUser { Email = dto.Email, UserName = dto.Email, FullName = dto.FullName };
        var result = await _users.CreateAsync(user, dto.Password);
        if (!result.Succeeded) return (false, string.Join("; ", result.Errors.Select(e => e.Description)), null);
        var role = dto.Role == AppRoles.Vendor ? AppRoles.Vendor : AppRoles.Customer;
        await _users.AddToRoleAsync(user, role);
        await SendEmailConfirmationAsync(user.Email!);
        var roles = await _users.GetRolesAsync(user);
        var (token, exp) = _tokens.CreateToken(user, roles);
        return (true, "Registered", new AuthResponseDto { Token = token, ExpiresAt = exp, Email = user.Email!, FullName = user.FullName, Roles = roles });
    }

    public async Task<(bool, string, AuthResponseDto?)> LoginAsync(LoginDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user == null || !await _users.CheckPasswordAsync(user, dto.Password))
            return (false, "Invalid credentials", null);
        if (!user.IsActive) return (false, "Account disabled", null);
        var roles = await _users.GetRolesAsync(user);
        var (token, exp) = _tokens.CreateToken(user, roles);
        return (true, "Login OK", new AuthResponseDto { Token = token, ExpiresAt = exp, Email = user.Email!, FullName = user.FullName, Roles = roles });
    }

    public async Task<(bool, string)> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user == null) return (true, "If the email exists, a reset link was sent.");
        var token = await _users.GeneratePasswordResetTokenAsync(user);
        await _email.SendAsync(user.Email!, "Reset Password", $"Reset token: {token}");
        return (true, "Reset link sent");
    }

    public async Task<(bool, string)> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user == null) return (false, "User not found");
        var r = await _users.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        return r.Succeeded ? (true, "Password updated") : (false, string.Join("; ", r.Errors.Select(e => e.Description)));
    }

    public async Task<(bool, string)> SendEmailConfirmationAsync(string email)
    {
        var user = await _users.FindByEmailAsync(email);
        if (user == null) return (false, "User not found");
        var token = await _users.GenerateEmailConfirmationTokenAsync(user);
        await _email.SendAsync(user.Email!, "Confirm your email", $"Confirmation token: {token}");
        return (true, "Confirmation email sent");
    }

    public async Task<(bool, string)> ConfirmEmailAsync(VerifyEmailDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);
        if (user == null) return (false, "User not found");
        var r = await _users.ConfirmEmailAsync(user, dto.Token);
        return r.Succeeded ? (true, "Email confirmed") : (false, string.Join("; ", r.Errors.Select(e => e.Description)));
    }
}
