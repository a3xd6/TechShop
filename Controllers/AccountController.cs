using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using TechShop.Data;
using TechShop.Models;
using TechShop.Models.ViewModels;

namespace TechShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Account/Login
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            var model = new LoginViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            ValidateLogin(model);

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            await _signInManager.SignInAsync(user, model.RememberMe);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Register
        [AllowAnonymous]
        public IActionResult Register(string? returnUrl = null)
        {
            var model = new RegisterViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            await ValidateRegisterAsync(model);

            if (!ModelState.IsValid)
                return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                FullName = model.FullName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Unable to create the account. Please try again.");
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, DbSeeder.UserRole);
            await _signInManager.SignInAsync(user, isPersistent: false);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Profile
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address
            };

            return View(model);
        }

        // POST: /Account/Profile
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                model.Email = user.Email ?? "";
                return View(model);
            }

            user.FullName = model.FullName;
            user.Address = model.Address;

            if (user.PhoneNumber != model.PhoneNumber)
                await _userManager.SetPhoneNumberAsync(user, model.PhoneNumber);

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["Success"] = "Profile updated successfully.";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            model.Email = user.Email ?? "";
            return View(model);
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }

        private void ValidateLogin(LoginViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Email is required.");
            }
            else if (!IsValidEmail(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError(nameof(model.Password), "Password is required.");
        }

        private async Task ValidateRegisterAsync(RegisterViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName))
            {
                ModelState.AddModelError(nameof(model.FullName), "Full name is required.");
            }
            else if (model.FullName.Trim().Length < 3)
            {
                ModelState.AddModelError(nameof(model.FullName), "Full name must be at least 3 characters.");
            }
            else if (model.FullName.Trim().Length > 100)
            {
                ModelState.AddModelError(nameof(model.FullName), "Full name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Email is required.");
            }
            else if (!IsValidEmail(model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Please enter a valid email address.");
            }
            else if (await _userManager.FindByEmailAsync(model.Email.Trim()) != null)
            {
                ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
            }

            if (string.IsNullOrWhiteSpace(model.PhoneNumber))
            {
                ModelState.AddModelError(nameof(model.PhoneNumber), "Phone number is required.");
            }
            else if (!Regex.IsMatch(model.PhoneNumber.Trim(), @"^\+?[0-9\s\-]{8,20}$"))
            {
                ModelState.AddModelError(nameof(model.PhoneNumber), "Please enter a valid phone number.");
            }

            if (!string.IsNullOrWhiteSpace(model.Address) && model.Address.Trim().Length > 250)
                ModelState.AddModelError(nameof(model.Address), "Address cannot exceed 250 characters.");

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Password is required.");
            }
            else
            {
                if (model.Password.Length < 6)
                    ModelState.AddModelError(nameof(model.Password), "Password must be at least 6 characters.");

                if (!model.Password.Any(char.IsUpper))
                    ModelState.AddModelError(nameof(model.Password), "Password must contain at least one uppercase letter.");

                if (!model.Password.Any(char.IsLower))
                    ModelState.AddModelError(nameof(model.Password), "Password must contain at least one lowercase letter.");

                if (!model.Password.Any(char.IsDigit))
                    ModelState.AddModelError(nameof(model.Password), "Password must contain at least one number.");
            }

            if (string.IsNullOrWhiteSpace(model.ConfirmPassword))
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Confirm password is required.");
            else if (model.Password != model.ConfirmPassword)
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Password and confirm password do not match.");
        }

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(
                email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
    }
}
