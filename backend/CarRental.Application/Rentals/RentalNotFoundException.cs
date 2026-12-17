namespace CarRental.Application.Rentals;

public sealed class RentalNotFoundException() : Exception("No rental found for this booking number.");
