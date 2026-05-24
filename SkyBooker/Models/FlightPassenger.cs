namespace SkyBooker.Models
{
    public enum SeatClass
    {
        Economy,
        Business,
        FirstClass
    }

    public class FlightPassenger
    {
        public int FlightId { get; set; }
        public int PassengerId { get; set; }
        public int BookingId { get; set; }

        public string? SeatNumber { get; set; }
        public SeatClass Class { get; set; }

        // Navigation properties
        public Flight Flight { get; set; }
        public Passenger Passenger { get; set; }
        public Booking Booking { get; set; }
    }
}