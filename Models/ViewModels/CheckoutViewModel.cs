using System.ComponentModel.DataAnnotations;
using TechShop.Models;

namespace TechShop.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shipping address is required")]
        [StringLength(250)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Payment method is required")]
        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

        // Credit card fields (only required if PaymentMethod == CreditCard)
        [Display(Name = "Card Number")]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be 16 digits")]
        public string? CardNumber { get; set; }

        [Display(Name = "Cardholder Name")]
        public string? CardHolderName { get; set; }

        [Display(Name = "Expiry Date (MM/YY)")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Format must be MM/YY")]
        public string? ExpiryDate { get; set; }

        [Display(Name = "CVV")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits")]
        public string? CVV { get; set; }

        [StringLength(500)]
        [Display(Name = "Order Notes (Optional)")]
        public string? Notes { get; set; }

        // Cart info to display on checkout page
        public List<CartItem> CartItems { get; set; } = new();
        public decimal TotalAmount => CartItems.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
    }
}
