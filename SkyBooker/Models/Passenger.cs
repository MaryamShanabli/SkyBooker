using System.ComponentModel.DataAnnotations;

namespace SkyBooker.Models
{
    public class Passenger
    {
        public int PassengerId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        public string PassportNumber { get; set; }

        // Navigation property
        public ICollection<FlightPassenger> FlightPassengers { get; set; } = new List<FlightPassenger>();
    }
}