using CarRental.Application.Abstractions;
using CarRental.Domain.Entities;

namespace CarRental.Application.Rentals.GetRentals;

public sealed class GetRentalByBookingNumberService(IRentalRepository repository)
{
    public async Task<RentalResponse> ExecuteAsync(string bookingNumber, CancellationToken ct)
    {
        var rental = await repository.FindAsync(Rental.NormalizeBooking(bookingNumber), ct)
            ?? throw new RentalNotFoundException();
        return RentalResponse.From(rental);
    }
}
