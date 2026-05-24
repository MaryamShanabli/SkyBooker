using Microsoft.AspNetCore.Identity;

namespace SkyBooker.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Navigation property
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}