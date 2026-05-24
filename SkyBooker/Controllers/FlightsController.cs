using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SkyBooker.Controllers
{
    [Authorize]
    public class FlightsController : Controller
    {
        private readonly SkyBookerDbContext _context;

        public FlightsController(SkyBookerDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Search()
        {
            ViewBag.Cities = _context.Airports
                .Where(a => a.City != null)
                .Select(a => a.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.Airlines = _context.Airlines.ToList();

            ViewBag.TotalActiveFlights = _context.Flights
                .Count(f => f.IsActive && f.AvailableSeats > 0);

            ViewBag.PopularDestinations = _context.Airports
                .Where(a => a.City != null)
                .Select(a => a.City)
                .Distinct()
                .Take(5)
                .ToList();

            ViewData["Title"] = "Search Flights - SkyBooker";
            ViewData["PageDescription"] = "Find and book your perfect flight";
            ViewData["WelcomeMessage"] = "Discover amazing destinations worldwide";

            ViewData["Today"] = DateTime.Now.ToString("yyyy-MM-dd");
            ViewData["Tomorrow"] = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            return View();
        }

        

        [HttpPost]
        public IActionResult Search(
            string DepartureCity,
            string ArrivalCity,
            DateTime? DepartureDate,
            decimal? MaxPrice,
            List<int> AirlineFilter,
            string SortBy)
        {
            ViewBag.Cities = _context.Airports
                .Where(a => a.City != null)
                .Select(a => a.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.Airlines = _context.Airlines.ToList();

            ViewBag.DepartureCity = DepartureCity;
            ViewBag.ArrivalCity = ArrivalCity;
            ViewBag.DepartureDate = DepartureDate;
            ViewBag.MaxPrice = MaxPrice;
            ViewBag.SelectedAirlines = AirlineFilter ?? new List<int>();
            ViewBag.SortBy = SortBy;

            ViewData["Title"] = "Search Results - SkyBooker";
            ViewData["SearchPerformed"] = true;

         
            var criteria = new List<string>();
            if (!string.IsNullOrWhiteSpace(DepartureCity))
                criteria.Add($"From: {DepartureCity}");
            if (!string.IsNullOrWhiteSpace(ArrivalCity))
                criteria.Add($"To: {ArrivalCity}");
            if (DepartureDate.HasValue)
                criteria.Add($"Date: {DepartureDate.Value:MMM dd, yyyy}");
            if (MaxPrice.HasValue)
                criteria.Add($"Max Price: ${MaxPrice.Value:F2}");

            ViewData["SearchCriteria"] = string.Join(" • ", criteria);

            
            var flights = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .Where(f => f.IsActive && f.AvailableSeats > 0)
                .AsQueryable();

            
            if (!string.IsNullOrWhiteSpace(DepartureCity))
                flights = flights.Where(f => f.DepartureAirport != null &&
                                             f.DepartureAirport.City == DepartureCity);

            if (!string.IsNullOrWhiteSpace(ArrivalCity))
                flights = flights.Where(f => f.ArrivalAirport != null &&
                                             f.ArrivalAirport.City == ArrivalCity);

            if (DepartureDate.HasValue)
                flights = flights.Where(f => f.DepartureTime.Date == DepartureDate.Value.Date);

            if (MaxPrice.HasValue)
                flights = flights.Where(f => f.BasePrice <= MaxPrice.Value);

            if (AirlineFilter != null && AirlineFilter.Any())
                flights = flights.Where(f => AirlineFilter.Contains(f.AirlineId));

           
            ViewData["SortDescription"] = SortBy switch
            {
                "price_asc" => "Price: Low to High",
                "price_desc" => "Price: High to Low",
                "time" => "Departure Time",
                "airline" => "Airline Name",
                _ => "Default"
            };

            flights = SortBy switch
            {
                "price_asc" => flights.OrderBy(f => f.BasePrice),
                "price_desc" => flights.OrderByDescending(f => f.BasePrice),
                "time" => flights.OrderBy(f => f.DepartureTime),
                "airline" => flights.OrderBy(f => f.Airline != null ? f.Airline.AirlineName : ""),
                _ => flights
            };

            var results = flights.ToList();

            
            ViewData["ResultsCount"] = results.Count;
            ViewData["TotalFlightsCount"] = _context.Flights.Count(f => f.IsActive);

            if (results.Any())
            {
                ViewData["PriceRange"] =
                    $"${results.Min(f => f.BasePrice):F2} - ${results.Max(f => f.BasePrice):F2}";

                ViewData["EarliestFlight"] =
                    results.Min(f => f.DepartureTime).ToString("MMM dd, HH:mm");

                ViewData["LatestFlight"] =
                    results.Max(f => f.DepartureTime).ToString("MMM dd, HH:mm");
            }

            return View(results);
        }

       
        [HttpGet]
        [Route("Flights/Details/{id}")]
        public IActionResult Details(int id)
        {
            var flight = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .FirstOrDefault(f => f.FlightId == id);

            if (flight == null)
                return NotFound();

            
            ViewBag.SimilarFlights = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .Where(f => f.FlightId != id &&
                            f.DepartureAirportId == flight.DepartureAirportId &&
                            f.IsActive &&
                            f.AvailableSeats > 0)
                .Take(3)
                .ToList();

            ViewData["Title"] = $"Flight {flight.FlightNumber} Details";

            
            var duration = flight.ArrivalTime - flight.DepartureTime;
            ViewData["FlightDuration"] =
                $"{(int)duration.TotalHours}h {duration.Minutes}m";

            
            ViewData["DaysUntilDeparture"] =
                (flight.DepartureTime.Date - DateTime.Now.Date).Days;

            ViewData["IsToday"] =
                flight.DepartureTime.Date == DateTime.Now.Date;

            ViewData["SeatAvailability"] =
                flight.AvailableSeats > 10 ? "Good" :
                flight.AvailableSeats > 0 ? "Limited" : "Sold Out";

            
            var similarPrices = _context.Flights
                .Where(f => f.DepartureAirportId == flight.DepartureAirportId &&
                            f.ArrivalAirportId == flight.ArrivalAirportId &&
                            f.FlightId != id)
                .Select(f => f.BasePrice)
                .ToList();

            if (similarPrices.Any())
            {
                var avgPrice = similarPrices.Average();

                if (flight.BasePrice < avgPrice)
                {
                    var discount =
                        ((avgPrice - flight.BasePrice) / avgPrice) * 100;

                    ViewData["DiscountPercentage"] = $"{discount:F0}%";
                    ViewData["AveragePrice"] = $"${avgPrice:F2}";
                }
            }

            
            ViewBag.TotalBookings = _context.Bookings
                .Count(b => b.FlightId == id &&
                            b.BookingStatus == BookingStatus.Confirmed);

            ViewBag.AirlineOtherFlights = _context.Flights
                .Count(f => f.AirlineId == flight.AirlineId &&
                            f.FlightId != id &&
                            f.IsActive);

            return View(flight);
        }
    }
}
