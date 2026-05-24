using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkyBooker.Models
{
    public enum BookingStatus
    {
        Confirmed,
        Cancelled,
        Completed
    }

    [Table("Bookings", Schema = "Transactions")]
    public class Booking
    {
        public int BookingId { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public int FlightId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime BookingDate { get; set; }

        [Required]
        [Range(1, 9)]
        public int NumberOfPassengers { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Required]
        public BookingStatus BookingStatus { get; set; }

        [Required]
        [StringLength(10)]
        public string BookingReference { get; set; }

        // Navigation properties
        public ApplicationUser User { get; set; }
        public Flight Flight { get; set; }
        public ICollection<FlightPassenger> FlightPassengers { get; set; } = new List<FlightPassenger>();
    }
}