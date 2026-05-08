using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ShippingMethod> ShippingMethods => Set<ShippingMethod>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Product>().HasIndex(p => p.Slug).IsUnique();
        b.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        b.Entity<Category>().HasIndex(c => c.Slug).IsUnique();
        b.Entity<Coupon>().HasIndex(c => c.Code).IsUnique();
        b.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();

        b.Entity<Order>().Property(p => p.Subtotal).HasPrecision(18,2);
        b.Entity<Order>().Property(p => p.Total).HasPrecision(18,2);
        b.Entity<Order>().Property(p => p.Discount).HasPrecision(18,2);
        b.Entity<Order>().Property(p => p.ShippingCost).HasPrecision(18,2);
        b.Entity<OrderItem>().Property(p => p.UnitPrice).HasPrecision(18,2);
        b.Entity<OrderItem>().Property(p => p.Subtotal).HasPrecision(18,2);
        b.Entity<CartItem>().Property(p => p.UnitPrice).HasPrecision(18,2);
        b.Entity<Payment>().Property(p => p.Amount).HasPrecision(18,2);
        b.Entity<ShippingMethod>().Property(p => p.Cost).HasPrecision(18,2);
        b.Entity<Coupon>().Property(p => p.Value).HasPrecision(18,2);
        b.Entity<Coupon>().Property(p => p.MinSubtotal).HasPrecision(18,2);
        b.Entity<ProductVariant>().Property(p => p.PriceModifier).HasPrecision(18,2);

        b.Entity<Category>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Cart>()
            .HasOne(c => c.User)
            .WithOne(u => u.Cart)
            .HasForeignKey<Cart>(c => c.UserId);

        b.Entity<WishlistItem>()
            .HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
    }
}
