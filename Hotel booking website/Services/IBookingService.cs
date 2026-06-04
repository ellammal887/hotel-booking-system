using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Services
{
    public interface IBookingService
    {
        Task<BookingDetailDto?> CreateBookingAsync(int userId, CreateBookingDto dto);
        Task<IEnumerable<BookingDto>> GetUserBookingHistoryAsync(int userId);
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync(); // Admin use
        Task<BookingDetailDto?> GetBookingByIdAsync(int id, int userId, string role);
        Task<bool> CancelBookingAsync(int id, int userId, string role);
        Task<OfferDto?> ValidateCouponAsync(string code);
    }
}
