using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;

namespace SkyBooker.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SkyBookerDbContext _context;

        public AdminController(SkyBookerDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            ViewBag.TotalRevenue = _context.Bookings.Sum(b => b.TotalPrice);

            ViewBag.TotalBookingsThisMonth = _context.Bookings
                .Count(b => b.BookingDate.Month == DateTime.Now.Month
                         && b.BookingDate.Year == DateTime.Now.Year);

            ViewBag.ActiveFlights = _context.Flights.Count();

            ViewBag.RegisteredUsers = _context.Users.Count();

            ViewBag.MonthlyRevenue = _context.Bookings
                .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
                .Select(g => new
                {
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    TotalRevenue = g.Sum(b => b.TotalPrice)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            ViewBag.PopularRoutes = _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
                .GroupBy(b => new
                {
                    From = b.Flight.DepartureAirport.AirportName,
                    To = b.Flight.ArrivalAirport.AirportName
                })
                .Select(g => new
                {
                    Route = g.Key.From + " → " + g.Key.To,
                    BookingCount = g.Count()
                })
                .OrderByDescending(x => x.BookingCount)
                .Take(10)
                .ToList();

            ViewBag.AirlinePerformance = _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .GroupBy(b => b.Flight.Airline.AirlineName)
                .Select(g => new
                {
                    AirlineName = g.Key,
                    BookingCount = g.Count()
                })
                .OrderByDescending(x => x.BookingCount)
                .ToList();

            var last30Days = DateTime.Now.AddDays(-30);
            ViewBag.BookingTrends = _context.Bookings
                .Where(b => b.BookingDate >= last30Days)
                .GroupBy(b => b.BookingDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    BookingCount = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return View();
        }

        public IActionResult Reports()
        {
            var reports = _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(reports);
        }
    }
}
