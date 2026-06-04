using System;

namespace HotelBookingApi.Models
{
    public class UserActivityLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Details { get; set; }

        // Navigation Properties
        public User? User { get; set; }
    }
}
