using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CarRental.Application.Abstractions;
using CarRental.Domain;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.Domain.Pricing;
using CarRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.API.Tests;

public class RentalApiTests : IDisposable
{
    private readonly RentalApiFactory _factory = new();
    private readonly HttpClient _client;
    private const string Rentals = "/api/rentals";
    private const string Deliveries = Rentals + "/deliveries";
    private const string ReturnUrl = Rentals + "/BK-1/return";
    private static readonly DateTimeOffset Start = DateTimeOffset.Parse("2026-01-01T08:00:00+05:00");
    private static readonly object End = new { returnDate = Start.AddHours(25), returnOdometer = 150 };
    private static object Delivery(string booking = "BK-1", string category = "EstateCar", int km = 100) =>
        new { bookingNumber = booking, registrationNumber = "TEST-001", customerPersonalId = "DEMO",
            category, deliveryDate = Start, deliveryOdometer = km };

    public RentalApiTests() => _client = _factory.CreateClient();
    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Creates_resource_and_persists_receipt_across_requests()
    {
        var delivery = await _client.PostAsJsonAsync(Deliveries, Delivery());
        Assert.Equal(HttpStatusCode.Created, delivery.StatusCode);
        Assert.EndsWith("/api/rentals/BK-1", delivery.Headers.Location!.AbsolutePath);
        var active = await _client.GetFromJsonAsync<JsonElement>(delivery.Headers.Location);
        Assert.Equal("Active", active.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, active.GetProperty("price").ValueKind);

        var returned = await _client.PostAsJsonAsync(ReturnUrl, End);
        Assert.Equal(HttpStatusCode.OK, returned.StatusCode);
        var receipt = await returned.Content.ReadFromJsonAsync<JsonElement>();
        var price = receipt.GetProperty("price");
        Assert.Equal(2, price.GetProperty("billableDays").GetInt32());
        Assert.Equal(50, price.GetProperty("distanceKm").GetInt32());
        Assert.Equal(260m, price.GetProperty("dailyCharges").GetDecimal());
        Assert.Equal(500m, price.GetProperty("distanceCharges").GetDecimal());
        Assert.Equal(760m, price.GetProperty("totalPrice").GetDecimal());

        var saved = await _client.GetFromJsonAsync<JsonElement>(Rentals + "/bk-1");
        Assert.Equal("Completed", saved.GetProperty("status").GetString());
        Assert.Equal(760m, saved.GetProperty("price").GetProperty("totalPrice").GetDecimal());
    }

    [Fact]
    public async Task Lists_and_filters_persisted_rentals()
    {
        await _client.PostAsJsonAsync(Deliveries, Delivery());
        await _client.PostAsJsonAsync(Deliveries, Delivery("BK-2"));
        await _client.PostAsJsonAsync(ReturnUrl, End);
        Assert.Equal(2, (await _client.GetFromJsonAsync<JsonElement[]>(Rentals))!.Length);
        var active = await _client.GetFromJsonAsync<JsonElement[]>(Rentals + "?status=Active");
        Assert.Equal("BK-2", Assert.Single(active!).GetProperty("bookingNumber").GetString());
    }

    [Theory]
    [InlineData("lost")]
    [InlineData("0")]
    [InlineData("Active,Completed")]
    [InlineData("Active&status=Completed")]
    public async Task Rejects_ambiguous_or_unknown_status_filters(string status)
    {
        var response = await _client.GetAsync($"{Rentals}?status={status}");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Duplicate_booking_and_second_return_are_conflicts()
    {
        await _client.PostAsJsonAsync(Deliveries, Delivery());
        Assert.Equal(HttpStatusCode.Conflict, (await _client.PostAsJsonAsync(Deliveries, Delivery("bk-1"))).StatusCode);
        await _client.PostAsJsonAsync(ReturnUrl, End);
        Assert.Equal(HttpStatusCode.Conflict, (await _client.PostAsJsonAsync(ReturnUrl, End)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await _client.PostAsJsonAsync(Deliveries, Delivery())).StatusCode);
    }

    [Fact]
    public async Task Unknown_booking_is_not_found()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Rentals + "/BK-1")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.PostAsJsonAsync(ReturnUrl, End)).StatusCode);
    }

    [Fact]
    public async Task Invalid_or_missing_inputs_return_problem_details()
    {
        foreach (var body in new[] { Delivery(" "), Delivery(category: "Boat"), Delivery(km: -1),
            new { bookingNumber = "B" }, new { deliveryDate = "invalid" } })
        {
            var response = await _client.PostAsJsonAsync(Deliveries, body);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }
        await _client.PostAsJsonAsync(Deliveries, Delivery());
        var invalid = new { returnDate = Start, returnOdometer = 99 };
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync(ReturnUrl, invalid)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.PostAsJsonAsync(ReturnUrl, End)).StatusCode);
    }

    [Fact]
    public async Task A_delivery_must_specify_exactly_one_category()
    {
        var response = await _client.PostAsJsonAsync(Deliveries, Delivery(category: "SmallCar, EstateCar"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<JsonElement[]>(Rentals))!);
    }

    [Fact]
    public async Task Missing_odometer_is_invalid_but_zero_is_a_valid_reading()
    {
        var delivery = await _client.PostAsJsonAsync(Deliveries, Delivery(km: 0));
        Assert.Equal(HttpStatusCode.Created, delivery.StatusCode);

        var missing = await _client.PostAsJsonAsync(ReturnUrl, new { returnDate = Start });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);

        var valid = await _client.PostAsJsonAsync(ReturnUrl, new { returnDate = Start, returnOdometer = 0 });
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
    }

    [Fact]
    public async Task Openapi_marks_the_required_delivery_and_return_fields()
    {
        var spec = await _client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var schemas = spec.GetProperty("components").GetProperty("schemas");
        var delivery = schemas.GetProperty("RegisterDeliveryRequest").GetProperty("required");
        var returned = schemas.GetProperty("RegisterReturnRequest").GetProperty("required");
        Assert.Equal(["bookingNumber", "category", "customerPersonalId", "deliveryDate", "deliveryOdometer", "registrationNumber"],
            delivery.EnumerateArray().Select(field => field.GetString()).Order());
        Assert.Equal(["returnDate", "returnOdometer"], returned.EnumerateArray().Select(field => field.GetString()).Order());
    }

    [Fact]
    public async Task Each_advertised_category_can_be_delivered_and_returned()
    {
        var categories = await _client.GetFromJsonAsync<string[]>("/api/vehicle-categories");
        Assert.Equal(Enum.GetNames<VehicleCategory>(), categories);
        foreach (var category in categories!)
        {
            var delivery = await _client.PostAsJsonAsync(Deliveries, Delivery(booking: category, category: category));
            Assert.Equal(HttpStatusCode.Created, delivery.StatusCode);
            var returned = await _client.PostAsJsonAsync($"{Rentals}/{category}/return", End);
            Assert.Equal(HttpStatusCode.OK, returned.StatusCode);
            var receipt = await returned.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(category, receipt.GetProperty("category").GetString());
            Assert.True(receipt.GetProperty("price").GetProperty("totalPrice").GetDecimal() > 0);
        }
    }

    [Fact]
    public async Task Return_uses_persisted_fractional_rates_even_when_current_rates_differ()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
            var earlierRental = Rental.RegisterDelivery("BK-1", "TEST-02", "DEMO",
                VehicleCategory.EstateCar, Start, 149, new(1.001m, 0.0037m));
            await repository.AddAsync(earlierRental, default);
        }

        var response = await _client.PostAsJsonAsync(ReturnUrl, new { returnDate = Start, returnOdometer = 150 });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = await _client.GetFromJsonAsync<JsonElement>(Rentals + "/BK-1");
        var price = saved.GetProperty("price");
        Assert.Equal(1.3013m, price.GetProperty("dailyCharges").GetDecimal());
        Assert.Equal(0.0037m, price.GetProperty("distanceCharges").GetDecimal());
        Assert.Equal(1.31m, price.GetProperty("totalPrice").GetDecimal());
    }

    [Fact]
    public async Task Database_rejects_duplicate_when_application_check_is_bypassed()
    {
        var response = await _client.PostAsJsonAsync(Deliveries, Delivery());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var scope = _factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
        var duplicate = Rental.RegisterDelivery("bk-1", "TEST-02", "DEMO",
            VehicleCategory.SmallCar, Start, 0, new(100m, 10m));
        await Assert.ThrowsAsync<RentalConflictException>(() => repository.AddAsync(duplicate, default));
    }

    [Fact]
    public async Task Saving_a_detached_rental_cannot_silently_succeed()
    {
        await _client.PostAsJsonAsync(Deliveries, Delivery());
        using var scope = _factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
        var detached = Assert.Single(await repository.ListAsync(null, default));
        detached.RegisterReturn(Start, 100, new EstateCarPricingStrategy());

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(detached, default));
    }

    [Fact]
    public async Task Stale_return_cannot_overwrite_the_first_receipt()
    {
        await _client.PostAsJsonAsync(Deliveries, Delivery());
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        Assert.Contains("Mode=Memory", db.Database.GetConnectionString());
        var repository = scope.ServiceProvider.GetRequiredService<IRentalRepository>();
        var stale = await repository.FindAsync("BK-1", default);
        await _client.PostAsJsonAsync(ReturnUrl, End);
        stale!.RegisterReturn(Start, 100, new EstateCarPricingStrategy());
        await Assert.ThrowsAsync<RentalConflictException>(() => repository.UpdateAsync(stale, default));
        var saved = await _client.GetFromJsonAsync<JsonElement>(Rentals + "/BK-1");
        Assert.Equal(760m, saved.GetProperty("price").GetProperty("totalPrice").GetDecimal());
    }
}
