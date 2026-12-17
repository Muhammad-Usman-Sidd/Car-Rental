using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRental.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialRentals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    BookingNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, collation: "NOCASE"),
                    RegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    CustomerPersonalId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    DeliveryDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    DeliveryOdometer = table.Column<int>(type: "INTEGER", nullable: false),
                    BaseDailyRateSnapshot = table.Column<decimal>(type: "TEXT", precision: 18, scale: 4, nullable: false),
                    BaseKmPriceSnapshot = table.Column<decimal>(type: "TEXT", precision: 18, scale: 4, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    ReturnDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    ReturnOdometer = table.Column<int>(type: "INTEGER", nullable: true),
                    BillableDays = table.Column<int>(type: "INTEGER", nullable: true),
                    DistanceKm = table.Column<int>(type: "INTEGER", nullable: true),
                    DailyCharges = table.Column<decimal>(type: "TEXT", precision: 29, scale: 5, nullable: true),
                    DistanceCharges = table.Column<decimal>(type: "TEXT", precision: 29, scale: 5, nullable: true),
                    TotalPrice = table.Column<decimal>(type: "TEXT", precision: 26, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", x => x.BookingNumber);
                    table.CheckConstraint("CK_Lifecycle", "(Status = 'Active' AND ReturnDate IS NULL AND ReturnOdometer IS NULL\n AND BillableDays IS NULL AND DistanceKm IS NULL AND DailyCharges IS NULL\n AND DistanceCharges IS NULL AND TotalPrice IS NULL)\nOR\n(Status = 'Completed' AND ReturnDate IS NOT NULL AND ReturnOdometer IS NOT NULL\n AND BillableDays IS NOT NULL AND BillableDays >= 1 AND DistanceKm IS NOT NULL\n AND DistanceKm = ReturnOdometer - DeliveryOdometer AND DailyCharges IS NOT NULL\n AND DistanceCharges IS NOT NULL AND TotalPrice IS NOT NULL)");
                    table.CheckConstraint("CK_Odometer", "DeliveryOdometer >= 0 AND (ReturnOdometer IS NULL OR ReturnOdometer >= DeliveryOdometer)");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rentals");
        }
    }
}
