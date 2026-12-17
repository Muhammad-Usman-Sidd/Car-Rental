using CarRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarRental.Infrastructure.Persistence.Configurations;

public sealed class RentalConfiguration : IEntityTypeConfiguration<Rental>
{
    public void Configure(EntityTypeBuilder<Rental> builder)
    {
        builder.ToTable("Rentals", table =>
        {
            table.HasCheckConstraint("CK_Odometer",
                "DeliveryOdometer >= 0 AND (ReturnOdometer IS NULL OR ReturnOdometer >= DeliveryOdometer)");
            table.HasCheckConstraint("CK_Lifecycle", """
                (Status = 'Active' AND ReturnDate IS NULL AND ReturnOdometer IS NULL
                 AND BillableDays IS NULL AND DistanceKm IS NULL AND DailyCharges IS NULL
                 AND DistanceCharges IS NULL AND TotalPrice IS NULL)
                OR
                (Status = 'Completed' AND ReturnDate IS NOT NULL AND ReturnOdometer IS NOT NULL
                 AND BillableDays IS NOT NULL AND BillableDays >= 1 AND DistanceKm IS NOT NULL
                 AND DistanceKm = ReturnOdometer - DeliveryOdometer AND DailyCharges IS NOT NULL
                 AND DistanceCharges IS NOT NULL AND TotalPrice IS NOT NULL)
                """);
        });
        builder.HasKey(r => r.BookingNumber);
        builder.Property(r => r.BookingNumber).HasMaxLength(64).UseCollation("NOCASE").ValueGeneratedNever();
        builder.Property(r => r.RegistrationNumber).HasMaxLength(32).IsRequired();
        builder.Property(r => r.CustomerPersonalId).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Category).HasConversion<string>();
        builder.Property(r => r.Status).HasConversion<string>().IsConcurrencyToken();
        builder.Property(r => r.BaseDailyRateSnapshot).HasPrecision(18, 4);
        builder.Property(r => r.BaseKmPriceSnapshot).HasPrecision(18, 4);
        builder.OwnsOne(r => r.Price, price =>
        {
            price.Property(p => p.BillableDays).HasColumnName("BillableDays");
            price.Property(p => p.DistanceKm).HasColumnName("DistanceKm");
            price.Property(p => p.DailyCharges).HasColumnName("DailyCharges").HasPrecision(29, 5);
            price.Property(p => p.DistanceCharges).HasColumnName("DistanceCharges").HasPrecision(29, 5);
            price.Property(p => p.TotalPrice).HasColumnName("TotalPrice").HasPrecision(26, 2);
        });
    }
}
