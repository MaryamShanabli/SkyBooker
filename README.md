# SkyBooker — Aviation Booking Web Application

A full-stack flight booking platform built with ASP.NET Core MVC, Entity Framework Core, and SQL Server. Supports passenger booking flows, multi-passenger ticketing, and a complete admin panel for managing airlines, airports, flights, and reports.

## Features

### Passenger Side
- **Flight Search** — Search flights by origin, destination, and date with real-time seat availability
- **Booking Flow** — Multi-passenger booking with per-passenger details (name, passport, DOB), seat class selection, and automatic price calculation
- **Booking Management** — View, manage, and cancel personal bookings; unique booking reference per reservation
- **User Authentication** — ASP.NET Core Identity (register, login, logout) with role-based access (Admin / User)

### Admin Panel
- **Flight Management** — Create, edit, deactivate flights; manage departure/arrival airports, times, prices, seat capacity
- **Airline Management** — Full CRUD for airlines with status (Active/Inactive)
- **Airport Management** — Full CRUD for airports with IATA codes, city, country, timezone
- **Reports Dashboard** — Booking statistics and flight popularity metrics

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET) |
| Language | C# |
| ORM | Entity Framework Core (Code-First) |
| Database | SQL Server |
| Auth | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap, HTML/CSS/JS |
| Architecture | MVC with Repository pattern via DbContext |

## Data Model

7 entities with proper relational design:

- **Airline** — AirlineId, Name, Code, Country, EstablishedYear, Status
- **Airport** — AirportId, Name, Code, City, Country, Timezone
- **Flight** — FlightId, FlightNumber, AirlineId, DepartureAirportId, ArrivalAirportId, DepartureTime, ArrivalTime, BasePrice, AvailableSeats, IsActive
- **ApplicationUser** — Extends ASP.NET Identity user
- **Booking** — BookingId, UserId, FlightId, BookingDate, NumberOfPassengers, TotalPrice, BookingStatus (Confirmed/Cancelled/Completed), BookingReference
- **Passenger** — PassengerId, FirstName, LastName, Email, PhoneNumber, DateOfBirth, PassportNumber
- **FlightPassenger** — Composite join table (FlightId, PassengerId, BookingId) linking multi-passenger bookings

Key relationships: Flight has separate FK to DepartureAirport and ArrivalAirport (both with `DeleteBehavior.Restrict`). FlightPassenger has a three-way composite key linking flights, passengers, and bookings.

## Setup

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB works for development)

### Steps

1. Clone the repository
2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SkyBookerDb;Trusted_Connection=True;"
   }
   ```
3. Apply migrations and seed data:
   ```bash
   dotnet ef database update
   ```
4. Run the application:
   ```bash
   dotnet run
   ```
5. The database seeds 5 airlines, 10 airports, 20 flights, and 3 sample passengers on first run via `DbInitializer`.

## Project Structure

```
SkyBooker/
├── Controllers/
│   ├── BookingsController.cs      # Booking creation, confirmation, cancellation
│   ├── FlightsController.cs       # Flight search and details
│   ├── AdminController.cs         # Admin dashboard and reports
│   ├── AdminFlightsController.cs  # Admin flight CRUD
│   ├── AdminAirlinesController.cs # Admin airline CRUD
│   └── AdminAirportsController.cs # Admin airport CRUD
├── Models/                        # EF Core entities + ViewModels
├── Data/
│   ├── SkyBookerDbContext.cs      # DbContext with model config + seed data
│   └── DbInitializer.cs          # Startup seeder
├── Views/                         # Razor views per controller
├── Areas/Identity/                # ASP.NET Identity pages
└── Migrations/                    # EF Core migration files
```

## Screenshots

> Add screenshots of the flight search, booking form, confirmation page, and admin dashboard here.
