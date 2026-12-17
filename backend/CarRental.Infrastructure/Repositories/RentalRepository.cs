using CarRental.Application.Abstractions;
using CarRental.Domain;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Infrastructure.Repositories;

public sealed class RentalRepository(RentalDbContext db) : IRentalRepository
{
    private const int SqlitePrimaryKeyViolation = 1555;
    private const int SqliteUniqueViolation = 2067;

    public Task<Rental?> FindAsync(string bookingNumber, CancellationToken ct) =>
        db.Rentals.SingleOrDefaultAsync(r => r.BookingNumber == bookingNumber, ct);

    public async Task<IReadOnlyList<Rental>> ListAsync(RentalStatus? status, CancellationToken ct)
    {
        var query = db.Rentals.AsNoTracking();
        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);
        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(Rental rental, CancellationToken ct)
    {
        db.Rentals.Add(rental);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException
            { SqliteExtendedErrorCode: SqlitePrimaryKeyViolation or SqliteUniqueViolation })
        {
            // A concurrent insert can win after the initial booking check.
            throw new RentalConflictException("This booking number is already registered.");
        }
    }

    public async Task UpdateAsync(Rental rental, CancellationToken ct)
    {
        if (db.Entry(rental).State == EntityState.Detached)
            throw new InvalidOperationException("Load the rental in this request before updating it.");

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new RentalConflictException($"Booking {rental.BookingNumber} has already been returned.");
        }
    }
}
