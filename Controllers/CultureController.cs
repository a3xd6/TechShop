using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace TechShop.Controllers
{
    public class CultureController : Controller
    {
        // POST: /Culture/Set?culture=ar-SA&returnUrl=/Products
        [HttpPost]
        public IActionResult Set(string culture, string returnUrl)
        {
            if (!string.IsNullOrEmpty(culture))
            {
                // Save culture in a cookie for 1 year
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        IsEssential = true
                    });
            }

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
                returnUrl = "/";

            return LocalRedirect(returnUrl);
        }
    }
}
