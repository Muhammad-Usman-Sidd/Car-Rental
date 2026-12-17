# Fleetdesk

A rental desk can register a handover, find a vehicle by booking or registration number, and record its return. The API calculates the price once and saves an itemised receipt. The React dashboard shows active and completed rentals, status filters and totals.

## Run locally

Install the .NET 10 SDK and Node.js with npm. Tested with SDK 10.0.405, Node 26.15.0 and npm 11.21.3. SQLite needs no separate server.

Clone the repository and open the project directory.

```sh
git clone https://github.com/Muhammad-Usman-Sidd/Car-Rental.git
cd Car-Rental
```

**Terminal 1** — from the solution root

```sh
dotnet restore
dotnet run --project backend/CarRental.API
```

The API applies migrations on startup. Open [Swagger UI](http://localhost:5080/swagger) or the [OpenAPI document](http://localhost:5080/swagger/v1/swagger.json).

**Terminal 2** — from the same root

```sh
cd frontend
npm ci
npm run dev
```

Open [Fleetdesk](http://localhost:5173). Vite proxies `/api` to port 5080. Deployments should serve the API under the same origin. Stop each server with Ctrl+C.

A fresh database is empty. For nine optional examples, run `./scripts/Add-DemoRentals.ps1` in PowerShell from the root with the API running. It skips existing bookings. Refresh the dashboard after running it.

## Try one rental

Select **Register delivery** and enter the values below, or use Swagger to POST the JSON to `/api/rentals/deliveries`. Use a fresh booking number each time.

```json
{
  "bookingNumber": "EX-2501",
  "registrationNumber": "TEST 42",
  "customerPersonalId": "DEMO-42",
  "category": "EstateCar",
  "deliveryDate": "2026-12-15T09:00:00+05:00",
  "deliveryOdometer": 12400
}
```

Open **EX-2501** in the table. The rental is active and has no price. Choose **Register return**, or POST to `/api/rentals/EX-2501/return`.

```json
{
  "returnDate": "2026-12-16T10:00:00+05:00",
  "returnOdometer": 12450
}
```

At the default rates, 25 hours and 50 km give **$260.00** in daily charges and **$500.00** in distance charges. Reopen the completed booking to see the saved **$760.00** receipt. The response carries `billableDays`, `distanceKm`, `dailyCharges`, `distanceCharges` and `totalPrice` under `price`.

## HTTP API

| Method | Path | Success |
| --- | --- | --- |
| GET | `/api/rentals` | 200, newest deliveries first. Optional `?status=Active` or `?status=Completed` |
| GET | `/api/rentals/{bookingNumber}` | 200, details including customer ID and any receipt |
| POST | `/api/rentals/deliveries` | 201, rental and Location header |
| POST | `/api/rentals/{bookingNumber}/return` | 200, rental with final price |
| GET | `/api/vehicle-categories` | 200, accepted category names |

All fields in the example POST bodies are required. Errors use Problem Details with a `detail` message or field-level `errors`. Invalid input returns 400, a missing booking 404, and duplicate deliveries or repeat returns 409.

## Rental rules

- Delivery creates one active rental for one vehicle. The supplied booking number is trimmed and uppercased. Use 1–64 ASCII letters, digits, hyphens or underscores. Registrations allow 32 characters and customer IDs 100.
- A booking can be delivered and returned only once. Return time must be at or after delivery. Readings are non-negative 32-bit integers in kilometres. An unchanged reading is valid.
- Send ISO 8601 timestamps with an offset or UTC suffix. The UI uses local time. The server subtracts `DateTimeOffset` values and bills each started 24-hour period, with a minimum of one. Exactly 24 hours costs one day. One tick more costs two.
- The API stores both base rates on delivery and calculates the price on return. A configuration change affects future deliveries. Rates are shared across the company. The customer ID identifies the renter only.

| Category | Price |
| --- | --- |
| SmallCar | `baseDailyRate × numberOfDays` |
| EstateCar | `(baseDailyRate × numberOfDays × 1.3) + (baseKmPrice × numberOfKm)` |
| Truck | `(baseDailyRate × numberOfDays × 1.5) + (baseKmPrice × numberOfKm × 1.5)` |

Small cars still report distance with zero distance charge. The API uses C# `decimal`, keeps both charge lines at full precision and rounds their sum to two places with `MidpointRounding.AwayFromZero`. The UI assumes USD in [format.ts](frontend/src/lib/format.ts).

## Design and dependencies

The four projects under `backend/` follow lightweight Clean Architecture. Each project has a distinct reason to change.

| Project | Direct project references | Responsibility |
| --- | --- | --- |
| CarRental.Domain | None | Rental lifecycle, pricing inputs, strategies and receipt |
| CarRental.Application | Domain | Delivery, return, list and detail services, response DTOs and persistence contracts |
| CarRental.Infrastructure | Application, Domain | EF Core 10, SQLite, migrations and configured rates |
| CarRental.API | Application, Infrastructure | ASP.NET Core controllers, validation, error handling and dependency injection |

**Return flow.** [RegisterReturnService](backend/CarRental.Application/Rentals/RegisterReturn/RegisterReturnService.cs) loads the booking and selects a strategy by category. [Rental](backend/CarRental.Domain/Entities/Rental.cs) validates the transition, measures elapsed time and distance, then passes its saved rates to the strategy. A failed validation leaves the rental active.

**Strategy and SOLID.** Each pricing strategy handles one formula under the same [contract](backend/CarRental.Domain/Pricing/IRentalPricingStrategy.cs). Add a category by extending the enum, implementing and registering a strategy in [Program.cs](backend/CarRental.API/Program.cs), and testing its formula. The rental workflow stays unchanged. The application owns separate repository and rate-provider interfaces. Replacing SQLite entails new provider configuration, migrations and error translation in Infrastructure. The pricing code stays intact.

**Client.** The React 19 and TypeScript app uses Vite and Tailwind. React Hook Form and Zod validate input. TanStack Query refreshes the list after writes. React displays the receipt supplied by the API. Another client can reuse the HTTP contract.

## Configuration and database

Edit [appsettings.json](backend/CarRental.API/appsettings.json) or set environment variables before starting the API. Restart to load changes. Both rates must be positive with up to four fractional digits.

| Environment variable | Default |
| --- | --- |
| `Pricing__BaseDailyRate` | 100 |
| `Pricing__BaseKmPrice` | 10 |
| `ConnectionStrings__Rentals` | `Data Source=rentals.db` |

The default file lives under `backend/CarRental.API`. The `Rentals` table uses a case-insensitive booking primary key to protect against simultaneous deliveries. EF uses the original status in the return update, so a stale request cannot overwrite a receipt. The optional breakdown shares the rental row. SQLite stores decimals as text. Database constraints check odometers and the consistency of active and completed rows.

For an explicit migration with the API stopped, run from the root

```sh
dotnet tool restore
dotnet ef database update -p backend/CarRental.Infrastructure -s backend/CarRental.API
```

After a model change, create and review the migration before updating the database.

```sh
dotnet ef migrations add DescribeChange -p backend/CarRental.Infrastructure -s backend/CarRental.API -o Persistence/Migrations
```

## Build and test

```sh
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
cd frontend
npm ci
npm run build
```

The xUnit projects in `backend/tests/` cover domain rules, service workflows and the HTTP API. Integration tests use `WebApplicationFactory` and an isolated in-memory SQLite database per test. A connection stays open across requests so tests can reload saved receipts. The frontend build type-checks the app and writes `frontend/dist`. Use the walkthrough above for browser verification.

## Limits

Use synthetic customer IDs. The demo has no authentication or access controls and stores identifiers unencrypted. The list hides ID values, but individual records expose them. Booking uniqueness does not prevent separate bookings for the same plate. The browser searches and pages the full rental list. A large deployment would need server-side paging, search and counts.
