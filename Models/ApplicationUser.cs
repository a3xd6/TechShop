using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TechShop.Models
{
    // Extends the default IdentityUser with additional profile fields
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
