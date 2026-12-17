using CarRental.Domain.Enums;

namespace CarRental.Domain.Pricing;

public sealed class TruckPricingStrategy : IRentalPricingStrategy
{
    public VehicleCategory Category => VehicleCategory.Truck;

    public PriceBreakdown Calculate(PricingConfiguration rates, int days, int km) =>
        new(days, km, rates.BaseDailyRate * days * 1.5m, rates.BaseKmPrice * km * 1.5m);
}
