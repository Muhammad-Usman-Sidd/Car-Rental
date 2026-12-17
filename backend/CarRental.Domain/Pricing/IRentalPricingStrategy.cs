using CarRental.Domain.Enums;

namespace CarRental.Domain.Pricing;

public interface IRentalPricingStrategy
{
    VehicleCategory Category { get; }
    PriceBreakdown Calculate(PricingConfiguration rates, int days, int km);
}
