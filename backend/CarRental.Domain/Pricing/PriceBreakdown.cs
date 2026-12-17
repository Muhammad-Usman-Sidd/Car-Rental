namespace CarRental.Domain.Pricing;

public sealed record PriceBreakdown(int BillableDays, int DistanceKm, decimal DailyCharges, decimal DistanceCharges)
{
    public decimal TotalPrice { get; private init; } =
        decimal.Round(DailyCharges + DistanceCharges, 2, MidpointRounding.AwayFromZero);
}
