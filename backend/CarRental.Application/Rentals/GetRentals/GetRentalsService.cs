using CarRental.Application.Abstractions;
using CarRental.Domain.Enums;

namespace CarRental.Application.Rentals.GetRentals;

public sealed class GetRentalsService(IRentalRepository repository)
{
    public async Task<RentalResponse[]> ExecuteAsync(RentalStatus? status, CancellationToken ct)
    {
        var rentals = await repository.ListAsync(status, ct);
        return rentals.OrderByDescending(r => r.DeliveryDate)
            .ThenBy(r => r.BookingNumber)
            .Select(r => RentalResponse.From(r, includeCustomer: false)).ToArray();
    }
}
