using System.ComponentModel.DataAnnotations;

namespace TechShop.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Localized names (optional — falls back to Name if null)
        [StringLength(100)]
        public string? Name_ar { get; set; }

        [StringLength(100)]
        public string? Name_es { get; set; }

        [StringLength(100)]
        public string? Name_zh { get; set; }

        // Navigation property: One category has many products
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
