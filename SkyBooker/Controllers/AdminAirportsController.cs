using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;

[Authorize(Roles = "Admin")]
public class AdminAirportsController : Controller
{
    private readonly SkyBookerDbContext _context;

    public AdminAirportsController(SkyBookerDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var airports = _context.Airports.ToList();
        return View(airports);
    }
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Airport airport)
    {
        if (ModelState.IsValid)
        {
            _context.Airports.Add(airport);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(airport);
    }
    public IActionResult Edit(int id)
    {
        var airport = _context.Airports.Find(id);
        if (airport == null)
            return NotFound();

        return View(airport);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Airport airport)
    {
        if (id != airport.AirportId)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(airport);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        return View(airport);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var airport = _context.Airports.FirstOrDefault(a => a.AirportId == id);
        if (airport == null)
            return NotFound();

        bool used = _context.Flights.Any(f =>
            f.DepartureAirportId == id || f.ArrivalAirportId == id);

        if (used)
        {
            ViewData["Error"] = "Cannot delete this airport because it is used by flights.";
            return View("Index", _context.Airports.ToList());
        }

        _context.Airports.Remove(airport);
        _context.SaveChanges();

        ViewData["Success"] = "Airport deleted successfully.";
        return View("Index", _context.Airports.ToList());
    }


    public IActionResult Details(int id)
    {
        var airport = _context.Airports
            .Include(a => a.DepartureFlights)
                .ThenInclude(f => f.Airline)
            .Include(a => a.ArrivalFlights)
                .ThenInclude(f => f.Airline)
            .FirstOrDefault(a => a.AirportId == id);

        if (airport == null)
            return NotFound();

        return View(airport);
    }
}
