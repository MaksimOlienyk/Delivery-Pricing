using System;

namespace Delivery
{
    public class DeliveryService
    {
        private readonly PricingOptions _options;

        public DeliveryService(PricingOptions? options = null)
        {
            _options = options ?? new PricingOptions();
        }

        public DeliveryResult Calculate(DeliveryRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.WeightKg <= 0)
                throw new ArgumentException("Weight must be > 0", nameof(request.WeightKg));

            if (request.DistanceKm <= 0)
                throw new ArgumentException("Distance must be > 0", nameof(request.DistanceKm));

            // 1. базова ціна = вага * тариф + відстань * тариф
            decimal basePrice =
                request.WeightKg * _options.BasePricePerKg +
                request.DistanceKm * _options.BasePricePerKm;

            // 2. множник за тип доставки
            if (request.Type == DeliveryType.Express)
            {
                basePrice *= _options.ExpressMultiplier;
            }

            // 3. промокод
            decimal discount = 0;
            string? appliedPromo = null;
            if (!string.IsNullOrWhiteSpace(request.PromoCode))
            {
                if (_options.PromoDiscounts.TryGetValue(request.PromoCode.Trim(), out int percent))
                {
                    if (percent < 0 || percent > 100)
                        throw new InvalidOperationException("Configured promo is out of range 0..100");

                    discount = Math.Round(basePrice * percent / 100m, 2);
                    appliedPromo = request.PromoCode.Trim();
                }
                else
                {
                    // невалідний промокод — на розсуд: або ігноруємо, або кидаємо виняток
                    // зробимо, що ігноруємо, але це можна протестувати
                    discount = 0;
                    appliedPromo = null;
                }
            }

            decimal finalPrice = Math.Round(basePrice - discount, 2);

            if (finalPrice < 0)
                finalPrice = 0;

            return new DeliveryResult
            {
                BasePrice = Math.Round(basePrice, 2),
                DiscountApplied = discount,
                FinalPrice = finalPrice,
                AppliedPromo = appliedPromo
            };
        }
    }
}
