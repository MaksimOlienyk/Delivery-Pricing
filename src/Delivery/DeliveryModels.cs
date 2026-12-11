using System;
using System.Collections.Generic;

namespace Delivery
{
    public enum DeliveryType
    {
        Standard,
        Express
    }

    public class DeliveryRequest
    {
        /// <summary>Вага посилки в кілограмах</summary>
        public decimal WeightKg { get; set; }

        /// <summary>Відстань у кілометрах</summary>
        public int DistanceKm { get; set; }

        /// <summary>Тип доставки</summary>
        public DeliveryType Type { get; set; }

        /// <summary>Промокод, може бути null або ""</summary>
        public string? PromoCode { get; set; }
    }

    public class DeliveryResult
    {
        public decimal BasePrice { get; set; }
        public decimal DiscountApplied { get; set; }
        public decimal FinalPrice { get; set; }
        public string? AppliedPromo { get; set; }
    }

    /// <summary>
    /// Проста "конфігурація" тарифів. У реалі — із БД чи конфіга.
    /// </summary>
    public class PricingOptions
    {
        public decimal BasePricePerKg { get; set; } = 20m;    // 20 грн/кг
        public decimal BasePricePerKm { get; set; } = 0.5m;   // 0.5 грн/км
        public decimal ExpressMultiplier { get; set; } = 1.5m; // експрес дорожчий на 50%

        // допустимі промокоди і їх знижка в %
        public Dictionary<string, int> PromoDiscounts { get; set; }
            = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "SALE10", 10 },
                { "FREESHIP", 100 },
                { "SPRING5", 5 }
            };
    }
}
