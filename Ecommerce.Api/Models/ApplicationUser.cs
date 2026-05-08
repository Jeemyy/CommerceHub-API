using Microsoft.AspNetCore.Identity;
namespace Ecommerce.Api.Models;
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<WishlistItem> Wishlist { get; set; } = new List<WishlistItem>();
    public Cart? Cart { get; set; }
}
