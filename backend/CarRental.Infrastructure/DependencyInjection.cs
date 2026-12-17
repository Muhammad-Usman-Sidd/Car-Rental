using CarRental.Application.Abstractions;
using CarRental.Domain.Pricing;
using CarRental.Infrastructure.Persistence;
using CarRental.Infrastructure.Pricing;
using CarRental.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRentalInfrastructure(this IServiceCollection services,
        string connectionString, PricingConfiguration rates)
    {
        services.AddDbContext<RentalDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddSingleton<IPricingConfigurationProvider>(new ConfiguredPricingProvider(rates));
        return services;
    }

    public static async Task MigrateRentalsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        await db.Database.MigrateAsync();
    }
}
