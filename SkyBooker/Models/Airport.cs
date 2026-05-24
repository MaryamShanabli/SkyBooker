using System.ComponentModel.DataAnnotations;

namespace SkyBooker.Models
{
    public class Airport
    {
        public int AirportId { get; set; }

        [Required]
        [StringLength(200)]
        public string AirportName { get; set; }

        [Required]
        [StringLength(3)]
        public string AirportCode { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Country { get; set; }

        public string? Timezone { get; set; }

        // Navigation properties
        public ICollection<Flight> DepartureFlights { get; set; } = new List<Flight>();
        public ICollection<Flight> ArrivalFlights { get; set; } = new List<Flight>();
    }
}