using System.Globalization;

namespace TechShop.Services
{
    public interface ICurrencyService
    {
        string GetCurrentCurrencyCode();
        string GetCurrentCurrencySymbol();
        decimal ConvertFromUsd(decimal usdAmount);
        string FormatPrice(decimal usdAmount);
    }

    public class CurrencyService : ICurrencyService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        // Exchange rates from USD (base currency) — rates as of 2025
        // SAR is officially pegged to USD at 3.75 | EUR ~0.91 | CNY ~7.27
        private static readonly Dictionary<string, (decimal Rate, string Symbol, string Code)> Currencies = new()
        {
            ["en-US"] = (1.00m,   "$",   "USD"),
            ["ar-SA"] = (3.75m,   "ر.س", "SAR"),
            ["es-ES"] = (0.91m,   "€",   "EUR"),
            ["zh-CN"] = (7.27m,   "¥",   "CNY")
        };

        public CurrencyService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentCulture()
        {
            var culture = CultureInfo.CurrentCulture.Name;
            return Currencies.ContainsKey(culture) ? culture : "en-US";
        }

        public string GetCurrentCurrencyCode()
        {
            return Currencies[GetCurrentCulture()].Code;
        }

        public string GetCurrentCurrencySymbol()
        {
            return Currencies[GetCurrentCulture()].Symbol;
        }

        public decimal ConvertFromUsd(decimal usdAmount)
        {
            var (rate, _, _) = Currencies[GetCurrentCulture()];
            return Math.Round(usdAmount * rate, 2);
        }

        public string FormatPrice(decimal usdAmount)
        {
            var (rate, symbol, code) = Currencies[GetCurrentCulture()];
            var converted = Math.Round(usdAmount * rate, 2);
            var culture = GetCurrentCulture();

            // Arabic puts symbol after the number
            if (culture == "ar-SA")
                return $"{converted:N2} {symbol}";

            // Chinese puts symbol before, no space
            if (culture == "zh-CN")
                return $"{symbol}{converted:N2}";

            // English (USD) and Spanish (EUR)
            return $"{symbol}{converted:N2}";
        }
    }
}
