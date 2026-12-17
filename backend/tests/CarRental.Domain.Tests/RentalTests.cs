using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;

namespace CarRental.Domain.Tests;

public class RentalTests
{
    private static readonly DateTimeOffset Start = new(2026, 1, 1, 12, 0, 0, TimeSpan.FromHours(5));
    private static readonly SmallCarPricingStrategy Strategy = new();
    private static Rental Deliver() => Rental.RegisterDelivery(" bk-1 ", "TEST", "DEMO", VehicleCategory.SmallCar,
        Start, 100, new(100m, 10m));

    [Fact]
    public void Delivery_creates_a_single_active_unpriced_rental()
    {
        var rental = Deliver();
        Assert.Equal("BK-1", rental.BookingNumber);
        Assert.Equal(RentalStatus.Active, rental.Status);
        Assert.Null(rental.ReturnDate);
        Assert.Null(rental.Price);
        Assert.Equal(100m, rental.BaseDailyRateSnapshot);
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(24, 0, 1)]
    [InlineData(24, 1, 2)]
    [InlineData(25, 0, 2)]
    [InlineData(48, 0, 2)]
    [InlineData(48, 1, 3)]
    public void Bills_started_periods_across_offsets(int hours, int ticks, int days)
    {
        var rental = Deliver();
        var end = Start.ToUniversalTime().AddHours(hours).AddTicks(ticks);
        rental.RegisterReturn(end, 100, Strategy);
        Assert.Equal(RentalStatus.Completed, rental.Status);
        Assert.Equal(end, rental.ReturnDate);
        Assert.Equal(days, rental.Price!.BillableDays);
        Assert.Equal(0, rental.Price.DistanceKm);
    }

    [Fact]
    public void A_mismatched_strategy_cannot_complete_the_rental()
    {
        var rental = Deliver();
        Assert.Throws<InvalidOperationException>(() => rental.RegisterReturn(Start, 125, new TruckPricingStrategy()));
        Assert.Null(rental.Price);
        Assert.Equal(RentalStatus.Active, rental.Status);
    }

    [Fact]
    public void Cannot_overwrite_a_return()
    {
        var rental = Deliver();
        rental.RegisterReturn(Start, 120, Strategy);
        Assert.Throws<RentalConflictException>(() => rental.RegisterReturn(Start.AddDays(2), 140, Strategy));
        Assert.Equal(120, rental.ReturnOdometer);
        Assert.Equal(20, rental.Price!.DistanceKm);
    }

    [Theory]
    [InlineData(-1, 101)]
    [InlineData(1, 99)]
    [InlineData(1, -1)]
    public void Invalid_return_leaves_rental_active(int hours, int km)
    {
        var rental = Deliver();
        Assert.Throws<RentalValidationException>(() => rental.RegisterReturn(Start.AddHours(hours), km, Strategy));
        Assert.Equal(RentalStatus.Active, rental.Status);
        Assert.Null(rental.Price);
    }

    [Theory]
    [InlineData(" ", 1, 0, false)]
    [InlineData("B", 0, 0, false)]
    [InlineData("B", 1, -1, false)]
    [InlineData("B", 1, 0, true)]
    public void Invalid_delivery_is_rejected(string booking, int category, int km, bool missingDate) =>
        Assert.Throws<RentalValidationException>(() => Rental.RegisterDelivery(booking, "TEST", "DEMO",
            (VehicleCategory)category, missingDate ? default : Start, km, new(1, 1)));
}
