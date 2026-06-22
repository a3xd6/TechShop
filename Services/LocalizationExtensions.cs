using System.Globalization;
using TechShop.Models;

namespace TechShop.Services
{
    public static class LocalizationExtensions
    {
        public static string GetLocalizedName(this Category cat)
        {
            return CultureInfo.CurrentUICulture.Name switch
            {
                "ar-SA" => cat.Name_ar ?? cat.Name,
                "es-ES" => cat.Name_es ?? cat.Name,
                "zh-CN" => cat.Name_zh ?? cat.Name,
                _        => cat.Name
            };
        }

        public static string GetLocalizedDescription(this Product product)
        {
            return CultureInfo.CurrentUICulture.Name switch
            {
                "ar-SA" => product.Description_ar ?? product.Description,
                "es-ES" => product.Description_es ?? product.Description,
                "zh-CN" => product.Description_zh ?? product.Description,
                _        => product.Description
            };
        }
    }
}
