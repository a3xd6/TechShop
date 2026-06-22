using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.Models.ViewModels;
using TechShop.Services;

namespace TechShop.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            ICartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
        }

        // GET: /Checkout
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var items = await _cartService.GetCartItemsAsync(userId);

            if (!items.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            var user = await _userManager.GetUserAsync(User);
            var vm = new CheckoutViewModel
            {
                FullName = user?.FullName ?? "",
                ShippingAddress = user?.Address ?? "",
                PhoneNumber = user?.PhoneNumber ?? "",
                CartItems = items
            };

            return View(vm);
        }

        // POST: /Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            var userId = _userManager.GetUserId(User)!;
            var items = await _cartService.GetCartItemsAsync(userId);

            // Re-attach cart items to view model so totals are correct on validation failure
            model.CartItems = items;

            if (!items.Any())
            {
                TempData["Error"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            // Validate credit card fields if CreditCard is chosen
            if (model.PaymentMethod == PaymentMethod.CreditCard)
            {
                if (string.IsNullOrWhiteSpace(model.CardNumber))
                    ModelState.AddModelError(nameof(model.CardNumber), "Card number is required");
                if (string.IsNullOrWhiteSpace(model.CardHolderName))
                    ModelState.AddModelError(nameof(model.CardHolderName), "Cardholder name is required");
                if (string.IsNullOrWhiteSpace(model.ExpiryDate))
                    ModelState.AddModelError(nameof(model.ExpiryDate), "Expiry date is required");
                if (string.IsNullOrWhiteSpace(model.CVV))
                    ModelState.AddModelError(nameof(model.CVV), "CVV is required");
            }

            if (!ModelState.IsValid)
                return View(model);

            // Verify stock and build order
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    ShippingAddress = model.ShippingAddress,
                    PhoneNumber = model.PhoneNumber,
                    PaymentMethod = model.PaymentMethod,
                    Notes = model.Notes,
                    Status = OrderStatus.Pending,
                    TotalAmount = 0
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); // get order Id

                decimal total = 0;
                foreach (var ci in items)
                {
                    if (ci.Product == null) continue;
                    if (ci.Product.StockQuantity < ci.Quantity)
                    {
                        ModelState.AddModelError("", $"Not enough stock for {ci.Product.Name}");
                        await transaction.RollbackAsync();
                        return View(model);
                    }

                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.Product.Price
                    };
                    _context.OrderItems.Add(orderItem);

                    // Decrement stock
                    ci.Product.StockQuantity -= ci.Quantity;

                    total += ci.Quantity * ci.Product.Price;
                }

                order.TotalAmount = total;
                await _context.SaveChangesAsync();

                // Clear cart
                await _cartService.ClearCartAsync(userId);

                await transaction.CommitAsync();

                return RedirectToAction(nameof(Confirmation), new { id = order.Id });
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "An error occurred placing your order. Please try again.");
                return View(model);
            }
        }

        // GET: /Checkout/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();
            return View(order);
        }
    }
}
