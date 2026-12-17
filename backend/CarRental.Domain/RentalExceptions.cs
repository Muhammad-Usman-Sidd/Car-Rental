namespace CarRental.Domain;

public sealed class RentalValidationException(string message) : Exception(message);
public sealed class RentalConflictException(string message) : Exception(message);
