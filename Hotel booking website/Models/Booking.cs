using System;
using System.Collections.Generic;

namespace HotelBookingApi.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = "Pending";
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public string ReferenceNumber { get; set; } = string.Empty;

        // Navigation Properties
        public User User { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<BookingHistory> History { get; set; } = new List<BookingHistory>();
    }
}
