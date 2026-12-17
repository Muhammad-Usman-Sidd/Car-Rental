using CarRental.Application.Rentals;
using CarRental.Domain;
using Microsoft.AspNetCore.Diagnostics;

namespace CarRental.API.Middleware;

public sealed class RentalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int? status = exception switch
        {
            RentalValidationException => StatusCodes.Status400BadRequest,
            RentalNotFoundException => StatusCodes.Status404NotFound,
            RentalConflictException => StatusCodes.Status409Conflict,
            _ => null
        };
        if (status is null) return false;
        await Results.Problem(statusCode: status, detail: exception.Message).ExecuteAsync(context);
        return true;
    }
}
