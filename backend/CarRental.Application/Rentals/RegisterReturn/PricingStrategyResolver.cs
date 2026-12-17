using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;

namespace CarRental.Application.Rentals.RegisterReturn;

public sealed class PricingStrategyResolver(IEnumerable<IRentalPricingStrategy> strategies)
{
    private readonly Dictionary<VehicleCategory, IRentalPricingStrategy> _strategies =
        strategies.ToDictionary(strategy => strategy.Category);

    public IRentalPricingStrategy Resolve(VehicleCategory category) =>
        _strategies.TryGetValue(category, out var strategy) ? strategy :
            throw new InvalidOperationException($"Missing pricing strategy for {category}.");
}
