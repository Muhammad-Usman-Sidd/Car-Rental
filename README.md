# Fleetdesk

Track car deliveries and returns with a React and TypeScript dashboard. The ASP.NET Core API calculates the final price and saves the receipt in SQLite using EF Core.

## Run locally

Requires the .NET 10 SDK and Node.js with npm. Open two terminals in the repository root.

**API** · [Swagger](http://localhost:5080/swagger)

```sh
dotnet run --project backend/CarRental.API
```

**Dashboard** · [localhost:5173](http://localhost:5173)

```sh
cd frontend
npm ci
npm run dev
```

The API creates `rentals.db` and applies migrations on startup. To load sample data, run `./scripts/Add-DemoRentals.ps1` from the root in PowerShell. Use fictional customer IDs since the demo has no authentication.

## Pricing

Delivery locks in the rates for a unique booking. Return it once, at or after delivery, with the same or higher odometer reading. Billing covers each started 24-hour period, with a one-day minimum.

| Vehicle | Daily charge | Distance charge |
| --- | --- | --- |
| Small car | daily rate × days | None |
| Estate car | daily rate × days × 1.3 | km rate × km driven |
| Truck | daily rate × days × 1.5 | km rate × km driven × 1.5 |

At the default rates of $100/day and $10/km, an estate car returned after 25 hours and 50 km costs **$760** ($260 for two days plus $500 for distance).

Edit `Pricing` or `ConnectionStrings` in [appsettings.json](backend/CarRental.API/appsettings.json) and restart the API. The UI assumes USD. Only the final total is rounded to cents, with midpoints rounded away from zero.

## API

| Method | Path |
| --- | --- |
| GET | `/api/rentals` (optional `?status=Active` or `?status=Completed`) |
| GET | `/api/rentals/{bookingNumber}` |
| POST | `/api/rentals/deliveries` |
| POST | `/api/rentals/{bookingNumber}/return` |
| GET | `/api/vehicle-categories` |

## Code and tests

[Rental](backend/CarRental.Domain/Entities/Rental.cs) controls delivery and return. Each vehicle category has its own [pricing strategy](backend/CarRental.Domain/Pricing), so adding a formula leaves the return workflow unchanged. Application services depend on repository and rate-provider interfaces. Infrastructure implements them, keeping SQLite out of the business rules.

Run the xUnit tests and build the frontend from the root. API tests use in-memory SQLite.

```sh
dotnet test -c Release
npm --prefix frontend run build
```
