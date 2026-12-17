using CarRental.Domain.Entities;
using CarRental.Domain.Enums;

namespace CarRental.Application.Abstractions;

public interface IRentalRepository
{
    Task<Rental?> FindAsync(string bookingNumber, CancellationToken ct);
    Task<IReadOnlyList<Rental>> ListAsync(RentalStatus? status, CancellationToken ct);
    Task AddAsync(Rental rental, CancellationToken ct);
    Task UpdateAsync(Rental rental, CancellationToken ct);
}
