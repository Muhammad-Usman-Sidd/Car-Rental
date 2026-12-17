using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace CarRental.API.Tests;

public sealed class RentalApiFactory : WebApplicationFactory<Program>
{
    // Keep the in-memory database alive between requests.
    private readonly SqliteConnection _keeper = new(
        $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared;Pooling=False");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _keeper.Open();
        builder.UseSetting("ConnectionStrings:Rentals", _keeper.ConnectionString);
        builder.UseSetting("Pricing:BaseDailyRate", "100");
        builder.UseSetting("Pricing:BaseKmPrice", "10");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _keeper.Dispose();
    }
}
