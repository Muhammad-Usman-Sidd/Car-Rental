using CarRental.Application.Rentals;
using CarRental.Application.Rentals.GetRentals;
using CarRental.Application.Rentals.RegisterDelivery;
using CarRental.Application.Rentals.RegisterReturn;
using CarRental.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/rentals")]
public sealed class RentalsController(GetRentalsService list, GetRentalByBookingNumberService details,
    RegisterDeliveryService delivery, RegisterReturnService returns) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<RentalResponse[]>> List([FromQuery] RentalStatus? status, CancellationToken ct)
    {
        // Enum binding also accepts numbers and combines comma-separated names.
        var suppliedStatus = Request.Query["status"].ToString();
        if (status.HasValue && !string.Equals(suppliedStatus, status.Value.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("status", "Choose one rental status by name.");
            return ValidationProblem(ModelState);
        }

        return await list.ExecuteAsync(status, ct);
    }

    [HttpGet("{bookingNumber}")]
    [ProducesResponseType(404)]
    [ProducesResponseType<RentalResponse>(200)]
    public Task<RentalResponse> Details(string bookingNumber, CancellationToken ct) =>
        details.ExecuteAsync(bookingNumber, ct);

    [HttpPost("deliveries")]
    [ProducesResponseType<RentalResponse>(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<RentalResponse>> Deliver(RegisterDeliveryRequest request, CancellationToken ct)
    {
        var deliveryRequest = new DeliveryRequest(request.BookingNumber, request.RegistrationNumber,
            request.CustomerPersonalId, request.Category, request.DeliveryDate, request.DeliveryOdometer);
        var rental = await delivery.ExecuteAsync(deliveryRequest, ct);
        return CreatedAtAction(nameof(Details), new { bookingNumber = rental.BookingNumber }, rental);
    }

    [HttpPost("{bookingNumber}/return")]
    [ProducesResponseType<RentalResponse>(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public Task<RentalResponse> Return(string bookingNumber, RegisterReturnRequest request, CancellationToken ct) =>
        returns.ExecuteAsync(bookingNumber, request.ReturnDate, request.ReturnOdometer, ct);
}
