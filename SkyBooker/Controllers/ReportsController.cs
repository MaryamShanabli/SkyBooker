using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;

[Authorize] 
public class ReportsController : Controller
{
    private readonly SkyBookerDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReportsController(SkyBookerDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var bookings = await _context.Bookings
            .Include(b => b.Flight).ThenInclude(f => f.Airline)
            .Include(b => b.Flight.DepartureAirport)
            .Include(b => b.Flight.ArrivalAirport)
            .Where(b => b.UserId == userId)
            .ToListAsync();

        ViewBag.TotalBookings = bookings.Count;
        ViewBag.TotalSpent = bookings.Sum(b => b.TotalPrice);
        ViewBag.UpcomingFlights = bookings.Count(b => b.Flight.DepartureTime > DateTime.Now);

        ViewBag.MonthlySpending = bookings
            .GroupBy(b => new { b.BookingDate.Year, b.BookingDate.Month })
            .Select(g => new
            {
                Month = $"{g.Key.Month}/{g.Key.Year}",
                Total = g.Sum(x => x.TotalPrice)
            })
            .OrderBy(x => x.Month)
            .ToList();

        ViewBag.AirlinesReport = bookings
            .GroupBy(b => b.Flight.Airline.AirlineName)
            .Select(g => new
            {
                Airline = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        return View();
    }
}
