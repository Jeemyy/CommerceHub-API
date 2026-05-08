using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Api.DTOs.Auth;
public class RegisterDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
    [Required] public string FullName { get; set; } = "";
    public string? Role { get; set; } // optional: Customer / Vendor
}
public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
public class AuthResponseDto
{
    public string Token { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public IList<string> Roles { get; set; } = new List<string>();
}
public class ForgotPasswordDto { [Required, EmailAddress] public string Email { get; set; } = ""; }
public class ResetPasswordDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Token { get; set; } = "";
    [Required, MinLength(6)] public string NewPassword { get; set; } = "";
}
public class VerifyEmailDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Token { get; set; } = "";
}
