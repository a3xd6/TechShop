using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechShop.Models;
using TechShop.Services;

namespace TechShop.Controllers
{
    [Authorize] // Only logged-in users can access cart
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ICartService cartService, UserManager<ApplicationUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var items = await _cartService.GetCartItemsAsync(userId);
            ViewBag.Total = items.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
            return View(items);
        }

        // POST: /Cart/Add  (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var userId = _userManager.GetUserId(User)!;
            var success = await _cartService.AddToCartAsync(userId, productId, quantity);

            if (!success)
                return Json(new { success = false, message = "Could not add to cart. Out of stock?" });

            var count = await _cartService.GetCartCountAsync(userId);
            return Json(new { success = true, message = "Added to cart!", count });
        }

        // POST: /Cart/Update  (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int cartItemId, int quantity)
        {
            var userId = _userManager.GetUserId(User)!;
            var success = await _cartService.UpdateQuantityAsync(userId, cartItemId, quantity);

            if (!success)
                return Json(new { success = false, message = "Update failed." });

            var total = await _cartService.GetCartTotalAsync(userId);
            var count = await _cartService.GetCartCountAsync(userId);
            return Json(new { success = true, total = total.ToString("F2"), count });
        }

        // POST: /Cart/Remove  (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var userId = _userManager.GetUserId(User)!;
            var success = await _cartService.RemoveFromCartAsync(userId, cartItemId);

            if (!success)
                return Json(new { success = false });

            var total = await _cartService.GetCartTotalAsync(userId);
            var count = await _cartService.GetCartCountAsync(userId);
            return Json(new { success = true, total = total.ToString("F2"), count });
        }

        // GET: /Cart/Count  (used by Navbar - returns just the count)
        [AllowAnonymous]
        public async Task<IActionResult> Count()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
                return Json(new { count = 0 });

            var userId = _userManager.GetUserId(User)!;
            var count = await _cartService.GetCartCountAsync(userId);
            return Json(new { count });
        }
    }
}
