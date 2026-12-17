using CarRental.Application.Abstractions;
using CarRental.Domain.Pricing;

namespace CarRental.Infrastructure.Pricing;

public sealed class ConfiguredPricingProvider(PricingConfiguration rates) : IPricingConfigurationProvider
{
    public PricingConfiguration GetCurrent() => rates;
}
