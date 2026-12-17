using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace CarRental.API.Tests;

public sealed class RentalApiFactory : WebApplicationFactory<Program>
{
    // A keeper connection preserves the named database between request scopes.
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
