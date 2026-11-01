using System.ComponentModel.DataAnnotations;

namespace HotelManagementSystem.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public int RoomId { get; set; }

        public Room? Room { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int NumberOfGuests { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsCheckedIn { get; set; }

        public bool IsCheckedOut { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}