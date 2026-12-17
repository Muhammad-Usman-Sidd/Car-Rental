using CarRental.Application.Abstractions;
using CarRental.Application.Rentals;
using CarRental.Application.Rentals.GetRentals;
using CarRental.Application.Rentals.RegisterDelivery;
using CarRental.Application.Rentals.RegisterReturn;
using CarRental.Domain;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;

namespace CarRental.Application.Tests;

public class RentalServicesTests
{
    private readonly TestRepository _repository = new();
    private readonly Rates _pricing = new();
    private readonly RegisterDeliveryService _deliver;
    private readonly RegisterReturnService _returns;
    private readonly DeliveryRequest _request = new("B-1", "TEST-01", "DEMO-1",
        VehicleCategory.EstateCar, DateTimeOffset.UnixEpoch, 100);

    public RentalServicesTests()
    {
        _deliver = new(_repository, _pricing);
        _returns = new(_repository, new([new SmallCarPricingStrategy(), new EstateCarPricingStrategy(),
            new TruckPricingStrategy()]));
    }

    [Fact]
    public async Task Delivery_is_persisted_and_can_be_retrieved_by_booking()
    {
        var result = await _deliver.ExecuteAsync(_request, default);
        var details = await new GetRentalByBookingNumberService(_repository).ExecuteAsync("b-1", default);
        Assert.Equal(result, details);
        Assert.Equal(RentalStatus.Active, details.Status);
        Assert.Null(details.Price);
    }

    [Fact]
    public async Task Duplicate_delivery_does_not_replace_original()
    {
        await _deliver.ExecuteAsync(_request, default);
        await Assert.ThrowsAsync<RentalConflictException>(() =>
            _deliver.ExecuteAsync(_request with { BookingNumber = " b-1 ", RegistrationNumber = "NEW" }, default));
        Assert.Equal("TEST-01", Assert.Single(_repository.Items).RegistrationNumber);
    }

    [Fact]
    public async Task Return_saves_price_and_uses_the_correct_category()
    {
        await _deliver.ExecuteAsync(_request with { Category = VehicleCategory.Truck }, default);
        var result = await Return();
        Assert.Equal(new PriceResponse(2, 50, 300, 750, 1050), result.Price);
        Assert.Equal(RentalStatus.Completed, result.Status);
        Assert.Equal(1, _repository.Updates);
    }

    [Fact]
    public async Task Rate_changes_apply_to_new_deliveries_only()
    {
        await _deliver.ExecuteAsync(_request, default);
        _pricing.Current = new(200, 20);
        await _deliver.ExecuteAsync(_request with { BookingNumber = "B-2" }, default);
        Assert.Equal(760m, (await Return()).Price!.TotalPrice);
        Assert.Equal(1520m, (await Return("B-2")).Price!.TotalPrice);
    }

    [Fact]
    public async Task Return_requires_existing_delivery()
    {
        await Assert.ThrowsAsync<RentalNotFoundException>(() => Return());
        Assert.Equal(0, _repository.Updates);
    }

    [Fact]
    public async Task Repeated_return_is_never_saved()
    {
        await _deliver.ExecuteAsync(_request, default);
        await Return();
        await Assert.ThrowsAsync<RentalConflictException>(() => Return());
        Assert.Equal(1, _repository.Updates);
    }

    [Fact]
    public async Task List_excludes_identification_numbers_and_respects_filter()
    {
        await _deliver.ExecuteAsync(_request, default);
        await _deliver.ExecuteAsync(_request with { BookingNumber = "B-2" }, default);
        await Return();
        var rentals = await new GetRentalsService(_repository).ExecuteAsync(RentalStatus.Active, default);
        var active = Assert.Single(rentals);
        Assert.Null(active.CustomerPersonalId);
        Assert.Equal("B-2", active.BookingNumber);
    }

    private Task<RentalResponse> Return(string booking = "B-1") =>
        _returns.ExecuteAsync(booking, _request.DeliveryDate.AddHours(25), 150, default);

    private sealed class Rates : IPricingConfigurationProvider
    {
        public PricingConfiguration Current { get; set; } = new(100, 10);
        public PricingConfiguration GetCurrent() => Current;
    }

    private sealed class TestRepository : IRentalRepository
    {
        public List<Rental> Items { get; } = [];
        public int Updates { get; private set; }

        public Task<Rental?> FindAsync(string bookingNumber, CancellationToken ct) =>
            Task.FromResult(Items.SingleOrDefault(r => r.BookingNumber == bookingNumber));

        public Task<IReadOnlyList<Rental>> ListAsync(RentalStatus? status, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<Rental>>(Items.Where(r => status == null || r.Status == status).ToList());

        public Task AddAsync(Rental rental, CancellationToken ct)
        {
            Items.Add(rental);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Rental rental, CancellationToken ct)
        {
            Updates++;
            return Task.CompletedTask;
        }
    }
}
