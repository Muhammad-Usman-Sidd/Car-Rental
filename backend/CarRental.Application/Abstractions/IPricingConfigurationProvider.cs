using CarRental.Domain.Pricing;

namespace CarRental.Application.Abstractions;

public interface IPricingConfigurationProvider
{
    PricingConfiguration GetCurrent();
}
