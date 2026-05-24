using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;

[Authorize(Roles = "Admin")]
public class AdminFlightsController : Controller
{
    private readonly SkyBookerDbContext _context;

    public AdminFlightsController(SkyBookerDbContext context)
    {
        _context = context;
    }

    public IActionResult FlightsList()
    {
        var flights = _context.Flights
            .Include(f => f.Airline)
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .ToList();

        return View(flights);
    }

    // GET: Create Flight
    public IActionResult CreateFlight()
    {
        ViewBag.Airlines = new SelectList(_context.Airlines, "AirlineId", "AirlineName");
        ViewBag.Airports = new SelectList(_context.Airports, "AirportId", "AirportName");
        return View(new Flight());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateFlight(Flight flight)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Airlines = new SelectList(_context.Airlines, "AirlineId", "AirlineName", flight.AirlineId);
            ViewBag.Airports = new SelectList(_context.Airports, "AirportId", "AirportName", flight.DepartureAirportId);
            return View(flight);
        }

        _context.Flights.Add(flight);
        _context.SaveChanges();
        return RedirectToAction(nameof(FlightsList));
    }

    // GET: Edit Flight
    public IActionResult EditFlight(int id)
    {
        var flight = _context.Flights.Find(id);
        if (flight == null) return NotFound();

        ViewBag.Airlines = new SelectList(_context.Airlines, "AirlineId", "AirlineName", flight.AirlineId);
        ViewBag.Airports = new SelectList(_context.Airports, "AirportId", "AirportName", flight.DepartureAirportId);
        return View(flight);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditFlight(Flight flight)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Airlines = new SelectList(_context.Airlines, "AirlineId", "AirlineName", flight.AirlineId);
            ViewBag.Airports = new SelectList(_context.Airports, "AirportId", "AirportName", flight.DepartureAirportId);
            return View(flight);
        }

        _context.Flights.Update(flight);
        _context.SaveChanges();
        return RedirectToAction(nameof(FlightsList));
    }

    [HttpPost]
    public IActionResult DeleteFlight(int id)
    {
        var flight = _context.Flights
            .Include(f => f.Bookings)
            .FirstOrDefault(f => f.FlightId == id);

        if (flight == null) return NotFound();

        if (flight.Bookings.Any())
        {
            ViewData["Error"] = "Cannot delete flight with existing bookings.";
            return RedirectToAction(nameof(FlightsList));
        }

        _context.Flights.Remove(flight);
        _context.SaveChanges();
        return RedirectToAction(nameof(FlightsList));
    }
}
