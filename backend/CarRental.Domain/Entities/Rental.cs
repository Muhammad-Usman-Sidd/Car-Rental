using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;

namespace CarRental.Domain.Entities;

public sealed class Rental
{
    public string BookingNumber { get; private set; } = null!;
    public string RegistrationNumber { get; private set; } = null!;
    public string CustomerPersonalId { get; private set; } = null!;
    public VehicleCategory Category { get; private set; }
    public DateTimeOffset DeliveryDate { get; private set; }
    public int DeliveryOdometer { get; private set; }
    public decimal BaseDailyRateSnapshot { get; private set; }
    public decimal BaseKmPriceSnapshot { get; private set; }
    public RentalStatus Status { get; private set; }
    public DateTimeOffset? ReturnDate { get; private set; }
    public int? ReturnOdometer { get; private set; }
    public PriceBreakdown? Price { get; private set; }

    private Rental() { }

    public static string NormalizeBooking(string number)
    {
        var key = Required(number, "Booking number", 64);
        if (key.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_'))
            throw new RentalValidationException("Use letters A–Z, digits, hyphens or underscores for the booking number.");
        return key.ToUpperInvariant();
    }

    public static Rental RegisterDelivery(string bookingNumber, string registrationNumber,
        string customerPersonalId, VehicleCategory category, DateTimeOffset deliveryDate,
        int deliveryOdometer, PricingConfiguration rates)
    {
        if (!Enum.IsDefined(category))
            throw new RentalValidationException("Choose a valid vehicle category.");
        if (deliveryDate == default)
            throw new RentalValidationException("A delivery date is required.");
        if (deliveryOdometer < 0)
            throw new RentalValidationException("Delivery odometer cannot be negative.");

        return new Rental
        {
            BookingNumber = NormalizeBooking(bookingNumber),
            RegistrationNumber = Required(registrationNumber, "Registration number", 32),
            CustomerPersonalId = Required(customerPersonalId, "Customer ID", 100),
            Category = category,
            DeliveryDate = deliveryDate,
            DeliveryOdometer = deliveryOdometer,
            BaseDailyRateSnapshot = rates.BaseDailyRate,
            BaseKmPriceSnapshot = rates.BaseKmPrice,
            Status = RentalStatus.Active
        };
    }

    public void RegisterReturn(DateTimeOffset returnDate, int returnOdometer, IRentalPricingStrategy strategy)
    {
        if (Status != RentalStatus.Active)
            throw new RentalConflictException("This rental has already been returned.");
        if (returnDate == default || returnDate < DeliveryDate)
            throw new RentalValidationException("Return time cannot be before delivery.");
        if (returnOdometer < DeliveryOdometer)
            throw new RentalValidationException("Return odometer cannot be lower than the delivery reading.");
        if (strategy.Category != Category)
            throw new InvalidOperationException("Pricing strategy does not match the rental category.");

        var days = BillableDays(returnDate - DeliveryDate);
        var distanceKm = returnOdometer - DeliveryOdometer;
        var rates = new PricingConfiguration(BaseDailyRateSnapshot, BaseKmPriceSnapshot);

        Price = strategy.Calculate(rates, days, distanceKm);
        ReturnDate = returnDate;
        ReturnOdometer = returnOdometer;
        Status = RentalStatus.Completed;
    }

    private static int BillableDays(TimeSpan elapsed)
    {
        var days = elapsed.Ticks / (decimal)TimeSpan.TicksPerDay;
        return Math.Max(1, (int)Math.Ceiling(days));
    }

    private static string Required(string value, string field, int limit)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > limit)
            throw new RentalValidationException($"{field} must contain 1 to {limit} characters.");
        return value.Trim();
    }
}
