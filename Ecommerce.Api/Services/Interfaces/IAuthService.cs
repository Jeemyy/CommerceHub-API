using Ecommerce.Api.DTOs.Auth;
namespace Ecommerce.Api.Services.Interfaces;
public interface IAuthService
{
    Task<(bool ok, string msg, AuthResponseDto? data)> RegisterAsync(RegisterDto dto);
    Task<(bool ok, string msg, AuthResponseDto? data)> LoginAsync(LoginDto dto);
    Task<(bool ok, string msg)> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<(bool ok, string msg)> ResetPasswordAsync(ResetPasswordDto dto);
    Task<(bool ok, string msg)> SendEmailConfirmationAsync(string email);
    Task<(bool ok, string msg)> ConfirmEmailAsync(VerifyEmailDto dto);
}
