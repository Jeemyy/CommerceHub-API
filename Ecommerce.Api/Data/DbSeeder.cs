using Ecommerce.Api.Models;
using Ecommerce.Api.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var ctx = sp.GetRequiredService<AppDbContext>();
        var roleMgr = sp.GetRequiredService<RoleManager<ApplicationRole>>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

        await ctx.Database.MigrateAsync();

        foreach (var r in new[] { AppRoles.Admin, AppRoles.Customer, AppRoles.Vendor })
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new ApplicationRole(r));

        async Task<ApplicationUser> EnsureUser(string email, string name, string role)
        {
            var u = await userMgr.FindByEmailAsync(email);
            if (u == null)
            {
                u = new ApplicationUser { UserName = email, Email = email, FullName = name, EmailConfirmed = true };
                await userMgr.CreateAsync(u, "Password123!");
                await userMgr.AddToRoleAsync(u, role);
            }
            return u;
        }

        var admin = await EnsureUser("admin@example.com", "Admin User", AppRoles.Admin);
        var vendor = await EnsureUser("vendor@example.com", "Vendor User", AppRoles.Vendor);
        var customer = await EnsureUser("customer@example.com", "Customer User", AppRoles.Customer);

        if (!ctx.Categories.Any())
        {
            var electronics = new Category { Name = "Electronics", Slug = "electronics" };
            var clothing = new Category { Name = "Clothing", Slug = "clothing" };
            ctx.Categories.AddRange(electronics, clothing);
            await ctx.SaveChangesAsync();

            ctx.Categories.Add(new Category { Name = "Phones", Slug = "phones", ParentId = electronics.Id });
            ctx.Categories.Add(new Category { Name = "Shirts", Slug = "shirts", ParentId = clothing.Id });
            await ctx.SaveChangesAsync();
        }

        if (!ctx.Products.Any())
        {
            var phones = ctx.Categories.First(c => c.Slug == "phones");
            var shirts = ctx.Categories.First(c => c.Slug == "shirts");
            ctx.Products.AddRange(
                new Product { Name = "SuperPhone X", Slug = "superphone-x", Description = "Flagship smartphone", Price = 899.99M, Stock = 50, CategoryId = phones.Id, VendorId = vendor.Id, Rating = 4.5 },
                new Product { Name = "Classic T-Shirt", Slug = "classic-tshirt", Description = "100% cotton tee", Price = 19.99M, Stock = 200, CategoryId = shirts.Id, VendorId = vendor.Id, Rating = 4.2 }
            );
            await ctx.SaveChangesAsync();
        }

        if (!ctx.ShippingMethods.Any())
        {
            ctx.ShippingMethods.AddRange(
                new ShippingMethod { Name = "Standard", Cost = 5.00M, EstimatedDays = 5 },
                new ShippingMethod { Name = "Express", Cost = 15.00M, EstimatedDays = 2 }
            );
            await ctx.SaveChangesAsync();
        }

        if (!ctx.Coupons.Any())
        {
            ctx.Coupons.Add(new Coupon { Code = "WELCOME10", Type = CouponType.Percentage, Value = 10, MinSubtotal = 50, ExpiresAt = DateTime.UtcNow.AddYears(1) });
            await ctx.SaveChangesAsync();
        }
    }
}
