using System.ComponentModel.DataAnnotations;
using CarRental.Domain.Enums;

namespace CarRental.API.Controllers;

public sealed class RegisterDeliveryRequest
{
    [Required, MaxLength(64)]
    public required string BookingNumber { get; init; }

    [Required, MaxLength(32)]
    public required string RegistrationNumber { get; init; }

    [Required, MaxLength(100)]
    public required string CustomerPersonalId { get; init; }

    public required VehicleCategory Category { get; init; }
    public required DateTimeOffset DeliveryDate { get; init; }

    [Range(0, int.MaxValue)]
    public required int DeliveryOdometer { get; init; }
}

public sealed class RegisterReturnRequest
{
    public required DateTimeOffset ReturnDate { get; init; }

    [Range(0, int.MaxValue)]
    public required int ReturnOdometer { get; init; }
}
