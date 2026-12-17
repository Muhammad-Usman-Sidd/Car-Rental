using CarRental.Application.Abstractions;
using CarRental.Domain;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;

namespace CarRental.Application.Rentals.RegisterDelivery;

public sealed record DeliveryRequest(string BookingNumber, string RegistrationNumber, string CustomerPersonalId,
    VehicleCategory Category, DateTimeOffset DeliveryDate, int DeliveryOdometer);

public sealed class RegisterDeliveryService(IRentalRepository repository, IPricingConfigurationProvider pricing)
{
    public async Task<RentalResponse> ExecuteAsync(DeliveryRequest request, CancellationToken ct)
    {
        var rental = Rental.RegisterDelivery(request.BookingNumber, request.RegistrationNumber,
            request.CustomerPersonalId, request.Category, request.DeliveryDate, request.DeliveryOdometer,
            pricing.GetCurrent());

        if (await repository.FindAsync(rental.BookingNumber, ct) is not null)
            throw new RentalConflictException("This booking number is already registered.");

        await repository.AddAsync(rental, ct);
        return RentalResponse.From(rental);
    }
}
