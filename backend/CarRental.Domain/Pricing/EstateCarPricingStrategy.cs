using CarRental.Domain.Enums;

namespace CarRental.Domain.Pricing;

public sealed class EstateCarPricingStrategy : IRentalPricingStrategy
{
    public VehicleCategory Category => VehicleCategory.EstateCar;

    public PriceBreakdown Calculate(PricingConfiguration rates, int days, int km) =>
        new(days, km, rates.BaseDailyRate * days * 1.3m, rates.BaseKmPrice * km);
}
