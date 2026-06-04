using System;

namespace HotelBookingApi.Models
{
    public class BookingHistory
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
        public string? Details { get; set; }

        // Navigation Properties
        public Booking Booking { get; set; } = null!;
    }
}
