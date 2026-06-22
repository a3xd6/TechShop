using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechShop.Data;
using TechShop.Models;
using TechShop.Models.ViewModels;

namespace TechShop.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Products")]
    public class ProductManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductManagementController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Admin/Products
        [Route("")]
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search));

            ViewBag.CurrentSearch = search;
            return View(await query.OrderByDescending(p => p.CreatedAt).ToListAsync());
        }

        // GET: Admin/Products/Create
        [Route("Create")]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new ProductViewModel());
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync();
                return View(model);
            }

            string? imageUrl = null;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                imageUrl = await SaveImageAsync(model.ImageFile);
                if (imageUrl == null)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), "Invalid image. Allowed: jpg, jpeg, png, gif, webp. Max 5MB.");
                    await PopulateCategoriesAsync();
                    return View(model);
                }
            }

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Description_ar = model.Description_ar,
                Description_es = model.Description_es,
                Description_zh = model.Description_zh,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                CategoryId = model.CategoryId,
                IsActive = model.IsActive,
                ImageUrl = imageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Products/Edit/5
        [Route("Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Description_ar = product.Description_ar,
                Description_es = product.Description_es,
                Description_zh = product.Description_zh,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryId = product.CategoryId,
                IsActive = product.IsActive,
                ExistingImageUrl = product.ImageUrl
            };

            await PopulateCategoriesAsync();
            return View(vm);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [Route("Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync();
                return View(model);
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Description = model.Description;
            product.Description_ar = model.Description_ar;
            product.Description_es = model.Description_es;
            product.Description_zh = model.Description_zh;
            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity;
            product.CategoryId = model.CategoryId;
            product.IsActive = model.IsActive;

            // Handle image upload (replace existing image)
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var newImageUrl = await SaveImageAsync(model.ImageFile);
                if (newImageUrl == null)
                {
                    ModelState.AddModelError(nameof(model.ImageFile), "Invalid image. Allowed: jpg, jpeg, png, gif, webp. Max 5MB.");
                    await PopulateCategoriesAsync();
                    model.ExistingImageUrl = product.ImageUrl;
                    return View(model);
                }

                // Delete old image
                DeleteImage(product.ImageUrl);
                product.ImageUrl = newImageUrl;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Products/Delete/5
        [Route("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [Route("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderItems)
                .Include(p => p.CartItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            // If product is in any order, soft delete (set inactive) instead of hard delete
            if (product.OrderItems.Any())
            {
                product.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deactivated (it is referenced in orders).";
            }
            else
            {
                // Remove from any carts first
                if (product.CartItems.Any())
                    _context.CartItems.RemoveRange(product.CartItems);

                DeleteImage(product.ImageUrl);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ----- helpers -----

        private async Task PopulateCategoriesAsync()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name");
        }

        private async Task<string?> SaveImageAsync(IFormFile file)
        {
            // Validate file type and size
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext)) return null;
            if (file.Length > 5 * 1024 * 1024) return null; // 5MB

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/products/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return;
            var path = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(path))
            {
                try { System.IO.File.Delete(path); } catch { /* ignore */ }
            }
        }
    }
}
