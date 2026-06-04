using System.Collections.Generic;

namespace HotelBookingApi.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalHotels { get; set; }
        public int TotalRooms { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveCustomers { get; set; }
        public List<RevenueStatDto> MonthlyRevenue { get; set; } = new List<RevenueStatDto>();
        public List<HotelDto> TopHotels { get; set; } = new List<HotelDto>();
    }

    public class RevenueStatDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }
}
