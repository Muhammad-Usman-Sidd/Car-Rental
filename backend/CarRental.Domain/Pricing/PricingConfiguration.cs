namespace CarRental.Domain.Pricing;

public sealed record PricingConfiguration
{
    private const decimal MaximumRate = 99_999_999_999_999.9999m;

    public decimal BaseDailyRate { get; }
    public decimal BaseKmPrice { get; }

    public PricingConfiguration(decimal baseDailyRate, decimal baseKmPrice)
    {
        BaseDailyRate = Validate(baseDailyRate, nameof(baseDailyRate));
        BaseKmPrice = Validate(baseKmPrice, nameof(baseKmPrice));
    }

    private static decimal Validate(decimal rate, string name)
    {
        if (rate <= 0 || rate > MaximumRate || decimal.Round(rate, 4) != rate)
            throw new ArgumentOutOfRangeException(name, "Rates must be positive with at most 14 whole and 4 fractional digits.");
        return rate;
    }
}
