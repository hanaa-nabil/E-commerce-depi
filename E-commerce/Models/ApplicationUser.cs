using Microsoft.AspNetCore.Identity;

namespace E_commerce.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Role { get; set; }
        public int? Age { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
