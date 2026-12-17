using CarRental.Domain.Enums;

namespace CarRental.Domain.Pricing;

public sealed class SmallCarPricingStrategy : IRentalPricingStrategy
{
    public VehicleCategory Category => VehicleCategory.SmallCar;

    public PriceBreakdown Calculate(PricingConfiguration rates, int days, int km) =>
        new(days, km, rates.BaseDailyRate * days, 0m);
}
