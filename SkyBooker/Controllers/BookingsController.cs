using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkyBooker.Data;
using SkyBooker.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SkyBooker.Controllers
{
    [Authorize]
    [Route("[controller]/[action]/{id?}")]
    public class BookingsController : Controller
    {
        private readonly SkyBookerDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(SkyBookerDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings/Create?flightId=1
        [HttpGet]
        public IActionResult Create(int flightId)
        {
            var flight = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .FirstOrDefault(f => f.FlightId == flightId && f.IsActive && f.AvailableSeats > 0);

            if (flight == null)
            {
                
                ViewData["ErrorMessage"] = "Flight not found or no seats available";
                ViewData["RedirectUrl"] = "/Flights/Search";
                return View("Error");
            }

            
            ViewBag.Flight = flight;
            ViewBag.SeatClasses = Enum.GetValues(typeof(SeatClass)).Cast<SeatClass>();

            
            ViewBag.FlightPopularity = _context.Bookings
                .Count(b => b.FlightId == flightId && b.BookingStatus == BookingStatus.Confirmed);
            ViewBag.AvailableSeatPercentage = (flight.AvailableSeats * 100) / 500; // Assuming max 500 seats

            
            ViewData["Title"] = $"Book Flight {flight.FlightNumber}";
            ViewData["PageDescription"] = "Complete your booking by providing passenger details";
            ViewData["BasePrice"] = flight.BasePrice;
            ViewData["DepartureDate"] = flight.DepartureTime.ToString("dddd, MMMM dd, yyyy");
            ViewData["TravelTime"] = (flight.ArrivalTime - flight.DepartureTime).ToString(@"hh\:mm");

            var model = new BookingCreateViewModel
            {
                FlightId = flightId,
                NumberOfPassengers = 1
            };

            model.Passengers.Add(new PassengerInputModel());

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    ViewData["ErrorMessage"] = "User not authenticated";
                    return View("Error");
                }

                var flight = await _context.Flights
                    .FirstOrDefaultAsync(f => f.FlightId == model.FlightId && f.IsActive);

                if (flight == null || flight.AvailableSeats < model.NumberOfPassengers)
                {
                    ModelState.AddModelError("", "Not enough seats available.");

                    
                    var flightForView = await _context.Flights
                        .Include(f => f.Airline)
                        .Include(f => f.DepartureAirport)
                        .Include(f => f.ArrivalAirport)
                        .FirstOrDefaultAsync(f => f.FlightId == model.FlightId);

                    ViewBag.Flight = flightForView;
                    ViewBag.SeatClasses = Enum.GetValues(typeof(SeatClass)).Cast<SeatClass>();

                    
                    ViewData["ErrorMessage"] = "Seats no longer available";
                    ViewData["AvailableSeats"] = flight?.AvailableSeats ?? 0;

                    return View(model);
                }

                var booking = new Booking
                {
                    UserId = user.Id,
                    FlightId = model.FlightId,
                    BookingDate = DateTime.UtcNow,
                    NumberOfPassengers = model.NumberOfPassengers,
                    TotalPrice = flight.BasePrice * model.NumberOfPassengers,
                    BookingStatus = BookingStatus.Confirmed,
                    BookingReference = GenerateBookingReference()
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                foreach (var passengerInput in model.Passengers)
                {
                    var passenger = new Passenger
                    {
                        FirstName = passengerInput.FirstName,
                        LastName = passengerInput.LastName,
                        Email = passengerInput.Email,
                        PhoneNumber = passengerInput.PhoneNumber,
                        DateOfBirth = passengerInput.DateOfBirth,
                        PassportNumber = passengerInput.PassportNumber
                    };

                    _context.Passengers.Add(passenger);
                    await _context.SaveChangesAsync();

                    var flightPassenger = new FlightPassenger
                    {
                        FlightId = model.FlightId,
                        PassengerId = passenger.PassengerId,
                        BookingId = booking.BookingId,
                        Class = passengerInput.SeatClass
                    };

                    _context.FlightPassengers.Add(flightPassenger);
                }

                flight.AvailableSeats -= model.NumberOfPassengers;
                await _context.SaveChangesAsync();

                
                TempData["BookingReference"] = booking.BookingReference;
                TempData["TotalPrice"] = booking.TotalPrice.ToString("F2");
                TempData["PassengerCount"] = booking.NumberOfPassengers;

                return RedirectToAction("Confirmation", new { bookingId = booking.BookingId });
            }

           
            var flightForValidation = await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .FirstOrDefaultAsync(f => f.FlightId == model.FlightId);

            ViewBag.Flight = flightForValidation;
            ViewBag.SeatClasses = Enum.GetValues(typeof(SeatClass)).Cast<SeatClass>();

            
            ViewData["ValidationErrors"] = ModelState.ErrorCount;
            ViewData["ModelStateIsValid"] = ModelState.IsValid;

            return View(model);
        }


        [HttpGet]
        public IActionResult Confirmation(int bookingId)
        {
            var booking = _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
                .FirstOrDefault(b => b.BookingId == bookingId);

            if (booking == null)
            {
                ViewData["ErrorMessage"] = "Booking not found";
                return View("Error");
            }

            
            ViewData["Title"] = "Booking Confirmation";
            ViewData["SuccessMessage"] = "Your booking has been confirmed successfully!";
            ViewData["ConfirmationTime"] = DateTime.Now.ToString("f");
            ViewData["NextSteps"] = "Check your email for the confirmation. You can view your booking details anytime.";

            
            ViewData["TempReference"] = TempData["BookingReference"];
            ViewData["TempPrice"] = TempData["TotalPrice"];
            ViewData["TempPassengers"] = TempData["PassengerCount"];

            
            ViewBag.UserEmail = User.Identity?.Name;
            ViewBag.BookingDate = booking.BookingDate.ToString("dd MMM yyyy");
            ViewBag.FlightDuration = (booking.Flight.ArrivalTime - booking.Flight.DepartureTime).ToString(@"hh\:mm");

            return View(booking);
        }

        
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var bookings = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
                .Where(b => b.UserId == user.Id)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            
            ViewData["Title"] = "My Bookings";
            ViewData["TotalBookings"] = bookings.Count;
            ViewData["ConfirmedBookings"] = bookings.Count(b => b.BookingStatus == BookingStatus.Confirmed);
            ViewData["TotalSpent"] = bookings.Sum(b => b.TotalPrice).ToString("F2");
            ViewData["LastBookingDate"] = bookings.FirstOrDefault()?.BookingDate.ToString("MMM dd, yyyy") ?? "No bookings yet";

            
            ViewBag.Statuses = Enum.GetValues(typeof(BookingStatus)).Cast<BookingStatus>();
            ViewBag.Years = bookings.Select(b => b.BookingDate.Year).Distinct().OrderDescending();

            return View(bookings);
        }

       
        [HttpGet]
        public IActionResult Details(int id)
        {
            var booking = _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.DepartureAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
                .Include(b => b.FlightPassengers)
                    .ThenInclude(fp => fp.Passenger)
                .FirstOrDefault(b => b.BookingId == id);

            if (booking == null)
            {
                ViewData["ErrorMessage"] = "Booking details not found";
                return View("Error");
            }

            
            ViewData["Title"] = $"Booking Details - {booking.BookingReference}";
            ViewData["MasterTitle"] = "Booking Information";
            ViewData["DetailTitle"] = "Passenger List";
            ViewData["BookingAge"] = (DateTime.Now - booking.BookingDate).Days;
            ViewData["CanCancel"] = booking.BookingStatus == BookingStatus.Confirmed &&
                                  booking.Flight.DepartureTime > DateTime.Now.AddDays(1);

            
            ViewBag.PassengerCount = booking.FlightPassengers.Count;
            ViewBag.SeatClasses = booking.FlightPassengers.Select(fp => fp.Class).Distinct();
            ViewBag.AveragePassengerAge = booking.FlightPassengers.Any()
                ? booking.FlightPassengers
                    .Select(fp => (DateTime.Now - fp.Passenger.DateOfBirth).Days / 365)
                    .Average().ToString("F1")
                : "N/A";

            return View(booking);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
            {
                ViewData["ErrorMessage"] = "Booking not found";
                return View("Error");
            }

            var user = await _userManager.GetUserAsync(User);
            if (booking.UserId != user.Id)
            {
                ViewData["ErrorMessage"] = "Unauthorized to cancel this booking";
                return View("Error");
            }

            if (booking.BookingStatus != BookingStatus.Confirmed)
            {
                TempData["ErrorMessage"] = "Only confirmed bookings can be canceled";
                return RedirectToAction("MyBookings");
            }

            booking.BookingStatus = BookingStatus.Cancelled;

            if (booking.Flight != null)
            {
                booking.Flight.AvailableSeats += booking.NumberOfPassengers;
            }

            await _context.SaveChangesAsync();

            
            TempData["CancelSuccess"] = true;
            TempData["CancelledReference"] = booking.BookingReference;
            TempData["RefundAmount"] = (booking.TotalPrice * 0.8m).ToString("F2"); // 80% refund example

            return RedirectToAction("MyBookings");
        }

        private string GenerateBookingReference()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }

    public class BookingCreateViewModel
    {
        public int FlightId { get; set; }
        [Range(1, 9, ErrorMessage = "Number of passengers must be between 1 and 9")]
        public int NumberOfPassengers { get; set; }
        public List<PassengerInputModel> Passengers { get; set; } = new List<PassengerInputModel>();
    }

    public class PassengerInputModel
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; } = DateTime.Now.AddYears(-25);

        [Required]
        [StringLength(20)]
        [Display(Name = "Passport Number")]
        public string PassportNumber { get; set; }

        [Required]
        [Display(Name = "Seat Class")]
        public SeatClass SeatClass { get; set; } = SeatClass.Economy;
    }
}