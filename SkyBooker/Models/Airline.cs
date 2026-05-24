using System.ComponentModel.DataAnnotations;

namespace SkyBooker.Models
{
    public enum AirlineStatus
    {
        Active,
        Inactive,
        Suspended
    }

    public class Airline
    {
        public int AirlineId { get; set; }

        [Required]
        [StringLength(100)]
        public string AirlineName { get; set; }

        [Required]
        [StringLength(3)]
        [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Airline code must be exactly 3 capital letters")]
        public string AirlineCode { get; set; }

        [Required]
        public string Country { get; set; }

        public string? LogoUrl { get; set; }

        [Range(1900, 2025)]
        public int EstablishedYear { get; set; }

        [Required]
        public AirlineStatus Status { get; set; }

        // Navigation property
        public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}