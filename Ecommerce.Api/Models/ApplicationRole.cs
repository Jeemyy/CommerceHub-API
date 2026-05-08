using Microsoft.AspNetCore.Identity;
namespace Ecommerce.Api.Models;
public class ApplicationRole : IdentityRole
{
    public ApplicationRole() : base() {}
    public ApplicationRole(string roleName) : base(roleName) {}
}
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
    public const string Vendor = "Vendor";
}
