using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;

[Authorize(Roles = "Admin")]
public class AdminAirlinesController : Controller
{
    private readonly SkyBookerDbContext _context;

    public AdminAirlinesController(SkyBookerDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var airlines = await _context.Airlines.ToListAsync();
        return View(airlines);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Airline airline)
    {
        if (!ModelState.IsValid)
            return View(airline);

        await _context.Airlines.AddAsync(airline);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var airline = await _context.Airlines.FindAsync(id);
        if (airline == null)
            return NotFound();

        return View(airline);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Airline airline)
    {
        if (id != airline.AirlineId)
            return NotFound();

        if (!ModelState.IsValid)
            return View(airline);

        _context.Update(airline);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var airline = await _context.Airlines.FindAsync(id);
        if (airline == null)
            return NotFound();

        bool hasFlights = await _context.Flights.AnyAsync(f => f.AirlineId == id);

        if (hasFlights)
        {
            ViewData["Error"] = "Cannot delete this airline because it has related flights.";
            return View("Index", await _context.Airlines.ToListAsync());
        }

        _context.Airlines.Remove(airline);
        await _context.SaveChangesAsync();

        ViewData["Success"] = "Airline deleted successfully.";
        return View("Index", await _context.Airlines.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var airline = await _context.Airlines
            .Include(a => a.Flights)
                .ThenInclude(f => f.DepartureAirport)
            .Include(a => a.Flights)
                .ThenInclude(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(a => a.AirlineId == id);

        if (airline == null)
            return NotFound();

        return View(airline);
    }
}
