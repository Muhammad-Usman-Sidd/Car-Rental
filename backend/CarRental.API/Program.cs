using System.Text.Json.Serialization;
using CarRental.API;
using CarRental.API.Middleware;
using CarRental.Application.Rentals.GetRentals;
using CarRental.Application.Rentals.RegisterDelivery;
using CarRental.Application.Rentals.RegisterReturn;
using CarRental.Domain.Pricing;
using CarRental.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new VehicleCategoryConverter());
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
});
services.AddSwaggerGen();
services.AddProblemDetails();
services.AddExceptionHandler<RentalExceptionHandler>();

services.AddRentalInfrastructure(
    builder.Configuration.GetConnectionString("Rentals") ?? throw new InvalidOperationException("Missing Rentals connection."),
    new PricingConfiguration(builder.Configuration.GetValue<decimal>("Pricing:BaseDailyRate"),
        builder.Configuration.GetValue<decimal>("Pricing:BaseKmPrice")));
services.AddSingleton<IRentalPricingStrategy, SmallCarPricingStrategy>();
services.AddSingleton<IRentalPricingStrategy, EstateCarPricingStrategy>();
services.AddSingleton<IRentalPricingStrategy, TruckPricingStrategy>();
services.AddSingleton<PricingStrategyResolver>();
services.AddScoped<RegisterDeliveryService>();
services.AddScoped<RegisterReturnService>();
services.AddScoped<GetRentalsService>();
services.AddScoped<GetRentalByBookingNumberService>();

var app = builder.Build();
await app.Services.MigrateRentalsAsync();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
await app.RunAsync();

public partial class Program;
