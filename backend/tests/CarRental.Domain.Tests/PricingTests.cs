using CarRental.Domain.Pricing;

namespace CarRental.Domain.Tests;

public class PricingTests
{
    private static readonly PricingConfiguration Rates = new(100m, 10m);

    [Fact]
    public void Small_car_ignores_distance_but_reports_kilometres()
    {
        var price = new SmallCarPricingStrategy().Calculate(Rates, 2, 50);
        Assert.Equal(new PriceBreakdown(2, 50, 200m, 0m), price);
        Assert.Equal(200m, price.TotalPrice);
    }

    [Fact]
    public void Estate_applies_premium_only_to_days()
    {
        var price = new EstateCarPricingStrategy().Calculate(Rates, 2, 50);
        Assert.Equal(new PriceBreakdown(2, 50, 260m, 500m), price);
        Assert.Equal(760m, price.TotalPrice);
    }

    [Fact]
    public void Truck_applies_premium_to_both_charges()
    {
        var price = new TruckPricingStrategy().Calculate(Rates, 2, 50);
        Assert.Equal(new PriceBreakdown(2, 50, 300m, 750m), price);
        Assert.Equal(1050m, price.TotalPrice);
    }

    [Fact]
    public void Zero_km_costs_only_the_daily_charge()
    {
        var rates = new PricingConfiguration(40m, 3m);
        Assert.Equal(40m, new SmallCarPricingStrategy().Calculate(rates, 1, 0).TotalPrice);
        Assert.Equal(52m, new EstateCarPricingStrategy().Calculate(rates, 1, 0).TotalPrice);
        Assert.Equal(60m, new TruckPricingStrategy().Calculate(rates, 1, 0).TotalPrice);
    }

    [Fact]
    public void Rounds_once_after_summing_and_away_from_zero()
    {
        var rates = new PricingConfiguration(1.001m, 0.0037m);
        Assert.Equal(1.31m, new EstateCarPricingStrategy().Calculate(rates, 1, 1).TotalPrice);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, 10)]
    [InlineData(10, -1)]
    public void Rejects_nonpositive_rates(int daily, int km) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PricingConfiguration(daily, km));

    [Fact]
    public void Rejects_rates_that_cannot_fit_the_snapshot_precision()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PricingConfiguration(100_000_000_000_000m, 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PricingConfiguration(1m, 0.00001m));
    }
}
