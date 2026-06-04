using System;

namespace HotelBookingApi.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string TransactionReference { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        // Navigation Properties
        public Booking Booking { get; set; } = null!;
    }
}
