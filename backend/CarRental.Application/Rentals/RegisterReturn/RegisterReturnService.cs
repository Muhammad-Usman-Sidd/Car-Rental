using CarRental.Application.Abstractions;
using CarRental.Domain.Entities;

namespace CarRental.Application.Rentals.RegisterReturn;

public sealed class RegisterReturnService(IRentalRepository repository, PricingStrategyResolver strategies)
{
    public async Task<RentalResponse> ExecuteAsync(string bookingNumber, DateTimeOffset returnDate,
        int returnOdometer, CancellationToken ct)
    {
        var rental = await repository.FindAsync(Rental.NormalizeBooking(bookingNumber), ct)
            ?? throw new RentalNotFoundException();
        rental.RegisterReturn(returnDate, returnOdometer, strategies.Resolve(rental.Category));
        await repository.UpdateAsync(rental, ct);
        return RentalResponse.From(rental);
    }
}
