using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;

namespace CarRental.Application.Rentals;

public sealed record PriceResponse(int BillableDays, int DistanceKm, decimal DailyCharges,
    decimal DistanceCharges, decimal TotalPrice)
{
    public static PriceResponse From(PriceBreakdown price) =>
        new(price.BillableDays, price.DistanceKm, price.DailyCharges, price.DistanceCharges, price.TotalPrice);
}

public sealed record RentalResponse(string BookingNumber, string RegistrationNumber,
    VehicleCategory Category, DateTimeOffset DeliveryDate, int DeliveryOdometer, RentalStatus Status,
    DateTimeOffset? ReturnDate, int? ReturnOdometer, PriceResponse? Price, string? CustomerPersonalId)
{
    public static RentalResponse From(Rental rental, bool includeCustomer = true) =>
        new(rental.BookingNumber, rental.RegistrationNumber, rental.Category,
            rental.DeliveryDate, rental.DeliveryOdometer, rental.Status,
            rental.ReturnDate, rental.ReturnOdometer,
            rental.Price is null ? null : PriceResponse.From(rental.Price),
            includeCustomer ? rental.CustomerPersonalId : null);
}
