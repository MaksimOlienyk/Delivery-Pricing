using Xunit;

namespace Delivery.Tests;

public class DeliveryServiceTests
{
    private readonly DeliveryService _service = new();

    [Fact]
    public void Calculate_RejectsNullRequest()
    {
        Assert.Throws<ArgumentNullException>("request", () => _service.Calculate(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Calculate_RejectsNonPositiveWeight(int weight)
    {
        var request = CreateRequest();
        request.WeightKg = weight;

        Assert.Throws<ArgumentException>("WeightKg", () => _service.Calculate(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Calculate_RejectsNonPositiveDistance(int distance)
    {
        var request = CreateRequest();
        request.DistanceKm = distance;

        Assert.Throws<ArgumentException>("DistanceKm", () => _service.Calculate(request));
    }

    [Theory]
    [InlineData(DeliveryType.Standard, 4500)]
    [InlineData(DeliveryType.Express, 6750)]
    public void Calculate_ReturnsBasePriceWithoutPromo(DeliveryType type, int expectedCents)
    {
        var request = CreateRequest();
        request.Type = type;

        var result = _service.Calculate(request);

        Assert.Equal(expectedCents / 100m, result.BasePrice);
        Assert.Equal(0m, result.DiscountApplied);
        Assert.Equal(expectedCents / 100m, result.FinalPrice);
        Assert.Null(result.AppliedPromo);
    }

    [Theory]
    [InlineData("SALE10", "SALE10")]
    [InlineData("sale10", "sale10")]
    [InlineData("Sale10", "Sale10")]
    [InlineData("  SALE10  ", "SALE10")]
    public void Calculate_AppliesSale10RegardlessOfCase(string code, string appliedCode)
    {
        var result = _service.Calculate(CreateRequest(code));

        Assert.Equal(45m, result.BasePrice);
        Assert.Equal(4.50m, result.DiscountApplied);
        Assert.Equal(40.50m, result.FinalPrice);
        Assert.Equal(appliedCode, result.AppliedPromo);
    }

    [Fact]
    public void Calculate_FreeshipWaivesTheWholePrice()
    {
        var result = _service.Calculate(CreateRequest("FREESHIP"));

        Assert.Equal(45m, result.BasePrice);
        Assert.Equal(45m, result.DiscountApplied);
        Assert.Equal(0m, result.FinalPrice);
        Assert.Equal("FREESHIP", result.AppliedPromo);
    }

    [Theory]
    [InlineData("UNKNOWN")]
    [InlineData("")]
    [InlineData("   ")]
    public void Calculate_IgnoresUnknownOrBlankPromo(string code)
    {
        var result = _service.Calculate(CreateRequest(code));

        Assert.Equal(45m, result.BasePrice);
        Assert.Equal(0m, result.DiscountApplied);
        Assert.Equal(45m, result.FinalPrice);
        Assert.Null(result.AppliedPromo);
    }

    [Fact]
    public void Calculate_RoundsAllAmountsToCents()
    {
        var service = new DeliveryService(new PricingOptions { BasePricePerKg = 0.745m });
        var request = new DeliveryRequest
        {
            WeightKg = 1m,
            DistanceKm = 1,
            Type = DeliveryType.Standard,
            PromoCode = "SALE10"
        };

        // База 1.245, знижка 0.1245, ціна після округленої знижки 1.125.
        var result = service.Calculate(request);

        Assert.Equal(1.24m, result.BasePrice);
        Assert.Equal(0.12m, result.DiscountApplied);
        Assert.Equal(1.12m, result.FinalPrice);
    }

    [Theory]
    [InlineData(150)]
    [InlineData(-1)]
    public void Calculate_RejectsOutOfRangePromoDiscount(int percent)
    {
        var options = new PricingOptions();
        options.PromoDiscounts.Add("BAD", percent);
        var service = new DeliveryService(options);

        Assert.Throws<InvalidOperationException>(() => service.Calculate(CreateRequest("BAD")));
    }

    [Fact]
    public void Calculate_HandlesLargeWeightAndMaximumDistance()
    {
        var request = new DeliveryRequest
        {
            WeightKg = 100_000_000_000_000_000_000m,
            DistanceKm = int.MaxValue,
            Type = DeliveryType.Standard
        };
        const decimal expectedPrice = 2_000_000_000_001_073_741_823.50m;

        var result = _service.Calculate(request);

        Assert.Equal(expectedPrice, result.BasePrice);
        Assert.Equal(expectedPrice, result.FinalPrice);
        Assert.Equal(0m, result.DiscountApplied);
    }

    private static DeliveryRequest CreateRequest(string? promoCode = null) => new()
    {
        WeightKg = 2m,
        DistanceKm = 10,
        Type = DeliveryType.Standard,
        PromoCode = promoCode
    };
}
