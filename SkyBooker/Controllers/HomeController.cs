using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;
using System.Diagnostics;

namespace SkyBooker.Controllers
{
    public class HomeController : Controller
    {
        private readonly SkyBookerDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(SkyBookerDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.TotalFlights = _context.Flights.Count(f => f.IsActive);
            ViewBag.TotalDestinations = _context.Airports.Select(a => a.City).Distinct().Count();
            ViewBag.TotalAirlines = _context.Airlines.Count(a => a.Status == AirlineStatus.Active);
            ViewBag.TotalBookings = _context.Bookings.Count(b => b.BookingStatus == BookingStatus.Confirmed);

            ViewData["Title"] = "SkyBooker - Your Travel Companion";
            ViewData["WelcomeMessage"] = "Discover amazing destinations around the world";
            ViewData["CurrentYear"] = DateTime.Now.Year;
            ViewData["FeaturedDestination"] = "Dubai"; 

            ViewBag.PopularFlights = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .Where(f => f.IsActive && f.AvailableSeats > 0)
                .OrderByDescending(f => _context.Bookings.Count(b => b.FlightId == f.FlightId))
                .Take(3)
                .ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Title"] = "Privacy Policy";
            ViewData["LastUpdated"] = "January 1, 2024";
            ViewData["ContactEmail"] = "privacy@skybooker.com";

            ViewBag.PolicyVersion = "2.1";
            ViewBag.Compliance = "GDPR, CCPA";

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            ViewData["ErrorTime"] = DateTime.Now.ToString("f");
            ViewData["SupportContact"] = "support@skybooker.com";

            ViewBag.TroubleshootingTips = new List<string>
            {
                "Refresh the page",
                "Clear your browser cache",
                "Check your internet connection",
                "Contact support if problem persists"
            };

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}