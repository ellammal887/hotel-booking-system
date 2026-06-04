using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HotelBookingApi.Data;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public DashboardService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            int hotelsCount = await _context.Hotels.CountAsync();
            int roomsCount = await _context.Rooms.CountAsync();
            int bookingsCount = await _context.Bookings.CountAsync(b => b.BookingStatus != "Cancelled");

            // Calculate Revenue: Success payments minus refunds/failed
            decimal totalRevenue = await _context.Payments
                .Where(p => p.Status == "Success")
                .SumAsync(p => p.Amount);
            
            decimal refundedRevenue = await _context.Payments
                .Where(p => p.Status == "Refunded")
                .SumAsync(p => p.Amount); // Amount will be negative in db, but we subtract it or sum it. 
            // In our code, we saved refund as a negative value, so SumAsync naturally subtracts it.
            // Let's make sure we do the correct calculation.
            totalRevenue += refundedRevenue;

            int activeCustomers = await _context.Users
                .Where(u => u.RoleId == 2) // RoleId 2 is Customer
                .CountAsync();

            // Monthly Revenue Breakdown
            // Group payments by Month
            var payments = await _context.Payments
                .Where(p => p.Status == "Success" || p.Status == "Refunded")
                .ToListAsync();

            var monthlyRevenue = payments
                .GroupBy(p => p.PaymentDate.ToString("MMMM yyyy"))
                .Select(g => new RevenueStatDto
                {
                    Month = g.Key,
                    Revenue = g.Sum(p => p.Amount)
                })
                .ToList();

            // Top Hotels: order hotels by booking count
            var topHotelsDb = await _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .OrderByDescending(h => h.Rooms.SelectMany(r => r.Bookings).Count(b => b.BookingStatus != "Cancelled"))
                .Take(5)
                .ToListAsync();

            var topHotels = _mapper.Map<List<HotelDto>>(topHotelsDb);

            return new DashboardStatsDto
            {
                TotalHotels = hotelsCount,
                TotalRooms = roomsCount,
                TotalBookings = bookingsCount,
                TotalRevenue = totalRevenue,
                ActiveCustomers = activeCustomers,
                MonthlyRevenue = monthlyRevenue,
                TopHotels = topHotels
            };
        }
    }
}
