using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Models;

namespace SkyBooker.Data
{
    public class SkyBookerDbContext : IdentityDbContext<ApplicationUser>
    {
        public SkyBookerDbContext(DbContextOptions<SkyBookerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Airport> Airports { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<FlightPassenger> FlightPassengers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure FlightPassenger many-to-many relationship with composite key
            modelBuilder.Entity<FlightPassenger>()
                .HasKey(fp => new { fp.FlightId, fp.PassengerId });

            modelBuilder.Entity<FlightPassenger>()
                .HasOne(fp => fp.Flight)
                .WithMany(f => f.FlightPassengers)
                .HasForeignKey(fp => fp.FlightId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FlightPassenger>()
                .HasOne(fp => fp.Passenger)
                .WithMany(p => p.FlightPassengers)
                .HasForeignKey(fp => fp.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FlightPassenger>()
                .HasOne(fp => fp.Booking)
                .WithMany(b => b.FlightPassengers)
                .HasForeignKey(fp => fp.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Flight relationships with airports
            modelBuilder.Entity<Flight>()
                .HasOne(f => f.DepartureAirport)
                .WithMany(a => a.DepartureFlights)
                .HasForeignKey(f => f.DepartureAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.ArrivalAirport)
                .WithMany(a => a.ArrivalFlights)
                .HasForeignKey(f => f.ArrivalAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Airlines
            modelBuilder.Entity<Airline>().HasData(
                new Airline { AirlineId = 1, AirlineName = "Emirates", AirlineCode = "EKK", Country = "UAE", EstablishedYear = 1985, Status = AirlineStatus.Active, LogoUrl = "/images/emirates. png" },
                new Airline { AirlineId = 2, AirlineName = "Turkish Airlines", AirlineCode = "THY", Country = "Turkey", EstablishedYear = 1933, Status = AirlineStatus.Active, LogoUrl = "/images/turkish.png" },
                new Airline { AirlineId = 3, AirlineName = "Qatar Airways", AirlineCode = "QTR", Country = "Qatar", EstablishedYear = 1993, Status = AirlineStatus.Active, LogoUrl = "/images/qatar.png" },
                new Airline { AirlineId = 4, AirlineName = "Lufthansa", AirlineCode = "LFT", Country = "Germany", EstablishedYear = 1953, Status = AirlineStatus.Active, LogoUrl = "/images/lufthansa.png" },
                new Airline { AirlineId = 5, AirlineName = "British Airways", AirlineCode = "BAW", Country = "United Kingdom", EstablishedYear = 1974, Status = AirlineStatus.Active, LogoUrl = "/images/british.png" }
            );

            // Seed Airports
            modelBuilder.Entity<Airport>().HasData(
                new Airport { AirportId = 1, AirportName = "John F. Kennedy International Airport", AirportCode = "JFK", City = "New York", Country = "USA", Timezone = "EST" },
                new Airport { AirportId = 2, AirportName = "Dubai International Airport", AirportCode = "DXB", City = "Dubai", Country = "UAE", Timezone = "GST" },
                new Airport { AirportId = 3, AirportName = "Istanbul Airport", AirportCode = "IST", City = "Istanbul", Country = "Turkey", Timezone = "TRT" },
                new Airport { AirportId = 4, AirportName = "London Heathrow Airport", AirportCode = "LHR", City = "London", Country = "United Kingdom", Timezone = "GMT" },
                new Airport { AirportId = 5, AirportName = "Charles de Gaulle Airport", AirportCode = "CDG", City = "Paris", Country = "France", Timezone = "CET" },
                new Airport { AirportId = 6, AirportName = "Frankfurt Airport", AirportCode = "FRA", City = "Frankfurt", Country = "Germany", Timezone = "CET" },
                new Airport { AirportId = 7, AirportName = "Hamad International Airport", AirportCode = "DOH", City = "Doha", Country = "Qatar", Timezone = "AST" },
                new Airport { AirportId = 8, AirportName = "Los Angeles International Airport", AirportCode = "LAX", City = "Los Angeles", Country = "USA", Timezone = "PST" },
                new Airport { AirportId = 9, AirportName = "Singapore Changi Airport", AirportCode = "SIN", City = "Singapore", Country = "Singapore", Timezone = "SGT" },
                new Airport { AirportId = 10, AirportName = "Tokyo Haneda Airport", AirportCode = "HND", City = "Tokyo", Country = "Japan", Timezone = "JST" }
            );

            // Seed Flights
            modelBuilder.Entity<Flight>().HasData(
                new Flight { FlightId = 1, FlightNumber = "EK201", AirlineId = 1, DepartureAirportId = 2, ArrivalAirportId = 1, DepartureTime = new DateTime(2025, 1, 15, 8, 30, 0), ArrivalTime = new DateTime(2025, 1, 15, 14, 45, 0), BasePrice = 850.00m, AvailableSeats = 250, IsActive = true },
                new Flight { FlightId = 2, FlightNumber = "EK202", AirlineId = 1, DepartureAirportId = 1, ArrivalAirportId = 2, DepartureTime = new DateTime(2025, 1, 16, 22, 15, 0), ArrivalTime = new DateTime(2025, 1, 17, 18, 30, 0), BasePrice = 920.00m, AvailableSeats = 280, IsActive = true },
                new Flight { FlightId = 3, FlightNumber = "TK123", AirlineId = 2, DepartureAirportId = 3, ArrivalAirportId = 4, DepartureTime = new DateTime(2025, 1, 18, 10, 0, 0), ArrivalTime = new DateTime(2025, 1, 18, 12, 30, 0), BasePrice = 320.00m, AvailableSeats = 180, IsActive = true },
                new Flight { FlightId = 4, FlightNumber = "TK124", AirlineId = 2, DepartureAirportId = 4, ArrivalAirportId = 3, DepartureTime = new DateTime(2025, 1, 19, 14, 45, 0), ArrivalTime = new DateTime(2025, 1, 19, 19, 15, 0), BasePrice = 340.00m, AvailableSeats = 190, IsActive = true },
                new Flight { FlightId = 5, FlightNumber = "QR450", AirlineId = 3, DepartureAirportId = 7, ArrivalAirportId = 4, DepartureTime = new DateTime(2025, 1, 20, 2, 30, 0), ArrivalTime = new DateTime(2025, 1, 20, 7, 45, 0), BasePrice = 680.00m, AvailableSeats = 220, IsActive = true },
                new Flight { FlightId = 6, FlightNumber = "QR451", AirlineId = 3, DepartureAirportId = 4, ArrivalAirportId = 7, DepartureTime = new DateTime(2025, 1, 21, 9, 0, 0), ArrivalTime = new DateTime(2025, 1, 21, 17, 30, 0), BasePrice = 710.00m, AvailableSeats = 230, IsActive = true },
                new Flight { FlightId = 7, FlightNumber = "LH456", AirlineId = 4, DepartureAirportId = 6, ArrivalAirportId = 1, DepartureTime = new DateTime(2025, 1, 22, 11, 15, 0), ArrivalTime = new DateTime(2025, 1, 22, 14, 30, 0), BasePrice = 780.00m, AvailableSeats = 200, IsActive = true },
                new Flight { FlightId = 8, FlightNumber = "LH457", AirlineId = 4, DepartureAirportId = 1, ArrivalAirportId = 6, DepartureTime = new DateTime(2025, 1, 23, 16, 0, 0), ArrivalTime = new DateTime(2025, 1, 24, 6, 45, 0), BasePrice = 800.00m, AvailableSeats = 210, IsActive = true },
                new Flight { FlightId = 9, FlightNumber = "BA789", AirlineId = 5, DepartureAirportId = 4, ArrivalAirportId = 8, DepartureTime = new DateTime(2025, 1, 24, 12, 0, 0), ArrivalTime = new DateTime(2025, 1, 24, 15, 15, 0), BasePrice = 950.00m, AvailableSeats = 240, IsActive = true },
                new Flight { FlightId = 10, FlightNumber = "BA790", AirlineId = 5, DepartureAirportId = 8, ArrivalAirportId = 4, DepartureTime = new DateTime(2025, 1, 25, 18, 30, 0), ArrivalTime = new DateTime(2025, 1, 26, 12, 45, 0), BasePrice = 980.00m, AvailableSeats = 260, IsActive = true },
                new Flight { FlightId = 11, FlightNumber = "EK567", AirlineId = 1, DepartureAirportId = 2, ArrivalAirportId = 9, DepartureTime = new DateTime(2025, 1, 26, 3, 0, 0), ArrivalTime = new DateTime(2025, 1, 26, 11, 30, 0), BasePrice = 1150.00m, AvailableSeats = 300, IsActive = true },
                new Flight { FlightId = 12, FlightNumber = "TK890", AirlineId = 2, DepartureAirportId = 3, ArrivalAirportId = 5, DepartureTime = new DateTime(2025, 1, 27, 7, 45, 0), ArrivalTime = new DateTime(2025, 1, 27, 10, 15, 0), BasePrice = 290.00m, AvailableSeats = 170, IsActive = true },
                new Flight { FlightId = 13, FlightNumber = "QR234", AirlineId = 3, DepartureAirportId = 7, ArrivalAirportId = 10, DepartureTime = new DateTime(2025, 1, 28, 1, 15, 0), ArrivalTime = new DateTime(2025, 1, 28, 16, 45, 0), BasePrice = 1320.00m, AvailableSeats = 270, IsActive = true },
                new Flight { FlightId = 14, FlightNumber = "LH678", AirlineId = 4, DepartureAirportId = 6, ArrivalAirportId = 9, DepartureTime = new DateTime(2025, 1, 29, 13, 30, 0), ArrivalTime = new DateTime(2025, 1, 30, 7, 0, 0), BasePrice = 1250.00m, AvailableSeats = 290, IsActive = true },
                new Flight { FlightId = 15, FlightNumber = "BA345", AirlineId = 5, DepartureAirportId = 4, ArrivalAirportId = 2, DepartureTime = new DateTime(2025, 1, 30, 21, 0, 0), ArrivalTime = new DateTime(2025, 1, 31, 7, 30, 0), BasePrice = 870.00m, AvailableSeats = 230, IsActive = true },
                new Flight { FlightId = 16, FlightNumber = "EK999", AirlineId = 1, DepartureAirportId = 2, ArrivalAirportId = 4, DepartureTime = new DateTime(2025, 2, 1, 4, 15, 0), ArrivalTime = new DateTime(2025, 2, 1, 8, 45, 0), BasePrice = 690.00m, AvailableSeats = 245, IsActive = true },
                new Flight { FlightId = 17, FlightNumber = "TK555", AirlineId = 2, DepartureAirportId = 3, ArrivalAirportId = 1, DepartureTime = new DateTime(2025, 2, 2, 15, 30, 0), ArrivalTime = new DateTime(2025, 2, 2, 19, 0, 0), BasePrice = 820.00m, AvailableSeats = 195, IsActive = true },
                new Flight { FlightId = 18, FlightNumber = "QR777", AirlineId = 3, DepartureAirportId = 7, ArrivalAirportId = 5, DepartureTime = new DateTime(2025, 2, 3, 23, 45, 0), ArrivalTime = new DateTime(2025, 2, 4, 5, 15, 0), BasePrice = 620.00m, AvailableSeats = 215, IsActive = true },
                new Flight { FlightId = 19, FlightNumber = "LH111", AirlineId = 4, DepartureAirportId = 6, ArrivalAirportId = 8, DepartureTime = new DateTime(2025, 2, 4, 10, 30, 0), ArrivalTime = new DateTime(2025, 2, 4, 13, 45, 0), BasePrice = 1050.00m, AvailableSeats = 265, IsActive = true },
                new Flight { FlightId = 20, FlightNumber = "BA222", AirlineId = 5, DepartureAirportId = 4, ArrivalAirportId = 10, DepartureTime = new DateTime(2025, 2, 5, 19, 0, 0), ArrivalTime = new DateTime(2025, 2, 6, 14, 30, 0), BasePrice = 1480.00m, AvailableSeats = 285, IsActive = true }
            );

            // Seed Passengers
            modelBuilder.Entity<Passenger>().HasData(
                new Passenger { PassengerId = 1, FirstName = "John", LastName = "Smith", Email = "john.smith@email.com", PhoneNumber = "+1234567890", DateOfBirth = new DateTime(1985, 5, 15), PassportNumber = "P12345678" },
                new Passenger { PassengerId = 2, FirstName = "Sarah", LastName = "Johnson", Email = "sarah.j@email.com", PhoneNumber = "+1987654321", DateOfBirth = new DateTime(1990, 8, 22), PassportNumber = "P87654321" },
                new Passenger { PassengerId = 3, FirstName = "Ahmed", LastName = "Ali", Email = "ahmed.ali@email.com", PhoneNumber = "+971501234567", DateOfBirth = new DateTime(1988, 3, 10), PassportNumber = "P55555555" }
            );
        }
    }
}