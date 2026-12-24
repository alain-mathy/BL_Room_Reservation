using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BL_Room_Reservation.Shared.Helpers
{
    public static class CurrencyHelper
    {
        public static string FormatPrice(this decimal amount, string currencyCode = "EUR")
        {
            string symbol = currencyCode.ToUpperInvariant() switch
            {
                "EUR" => "€",
                "USD" => "$",
                "GBP" => "£",
                "CHF" => "CHF",
                "CAD" => "CA$",
                _ => currencyCode.ToUpperInvariant()
            };

            return currencyCode.ToUpperInvariant() switch
            {
                "USD" or "GBP" or "CAD" => $"{symbol}{amount.ToString("0.00", CultureInfo.InvariantCulture)}",
                _ => $"{amount.ToString("0.00", CultureInfo.GetCultureInfo("fr-BE"))} {symbol}"
            };
        }
    }
}
