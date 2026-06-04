using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HotelBookingApi.Data;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;
using HotelBookingApi.Repositories;

namespace HotelBookingApi.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Booking> _bookingRepo;
        private readonly IGenericRepository<Payment> _paymentRepo;
        private readonly IMapper _mapper;

        public BookingService(
            ApplicationDbContext context,
            IGenericRepository<Booking> bookingRepo,
            IGenericRepository<Payment> paymentRepo,
            IMapper mapper)
        {
            _context = context;
            _bookingRepo = bookingRepo;
            _paymentRepo = paymentRepo;
            _mapper = mapper;
        }

        public async Task<BookingDetailDto?> CreateBookingAsync(int userId, CreateBookingDto dto)
        {
            // 1. Date Validations
            if (dto.CheckInDate.Date < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Check-in date cannot be in the past.");
            }
            if (dto.CheckOutDate.Date <= dto.CheckInDate.Date)
            {
                throw new ArgumentException("Check-out date must be after check-in date.");
            }

            // 2. Fetch Room & User
            var room = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            var user = await _context.Users.FindAsync(userId);

            if (room == null || user == null)
            {
                throw new KeyNotFoundException("Selected room or user not found.");
            }

            // 3. Room Availability Check
            var hasOverlap = await _context.Bookings
                .AnyAsync(b => b.RoomId == dto.RoomId &&
                               b.BookingStatus != "Cancelled" &&
                               !(dto.CheckOutDate <= b.CheckInDate || dto.CheckInDate >= b.CheckOutDate));

            if (hasOverlap)
            {
                throw new InvalidOperationException("The room is already booked for the selected dates.");
            }

            // 4. Calculate Nights and Base Price
            int nights = (dto.CheckOutDate.Date - dto.CheckInDate.Date).Days;
            decimal totalAmount = room.PricePerNight * nights;

            // 5. Apply Offers / Coupons
            decimal discount = 0;
            if (!string.IsNullOrWhiteSpace(dto.CouponCode))
            {
                var offer = await _context.Offers
                    .FirstOrDefaultAsync(o => o.CouponCode == dto.CouponCode && 
                                              o.IsActive && 
                                              o.StartDate <= DateTime.UtcNow && 
                                              o.EndDate >= DateTime.UtcNow);
                if (offer != null)
                {
                    discount = totalAmount * (offer.DiscountPercentage / 100);
                    totalAmount -= discount;
                }
            }

            // 6. Generate Reference Number
            string refNumber = "BK-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            // 7. Create Booking
            var booking = new Booking
            {
                UserId = userId,
                RoomId = dto.RoomId,
                CheckInDate = dto.CheckInDate.Date,
                CheckOutDate = dto.CheckOutDate.Date,
                NumberOfGuests = dto.NumberOfGuests,
                TotalAmount = totalAmount,
                BookingStatus = "Confirmed", // Automatically confirm on successful payment mock
                BookingDate = DateTime.UtcNow,
                ReferenceNumber = refNumber
            };

            await _bookingRepo.AddAsync(booking);
            await _bookingRepo.SaveAsync();

            // 8. Process Mock Payment
            // Simulate failure if CVV is '999'
            string paymentStatus = dto.Cvv == "999" ? "Failed" : "Success";
            if (paymentStatus == "Failed")
            {
                booking.BookingStatus = "Pending"; // Set status to pending if payment fails
                _bookingRepo.Update(booking);
                await _bookingRepo.SaveAsync();
            }

            string txnRef = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount = totalAmount,
                PaymentDate = DateTime.UtcNow,
                TransactionReference = txnRef,
                Status = paymentStatus
            };

            await _paymentRepo.AddAsync(payment);
            await _paymentRepo.SaveAsync();

            // 9. Add Audit History
            var history = new BookingHistory
            {
                BookingId = booking.Id,
                Action = "Created",
                ActionDate = DateTime.UtcNow,
                Details = $"Booking created with reference {refNumber}. Payment status: {paymentStatus} ({txnRef})."
            };
            await _context.BookingHistories.AddAsync(history);

            // 10. Log User Activity
            var activityLog = new UserActivityLog
            {
                UserId = userId,
                Action = "Booking Creation",
                Timestamp = DateTime.UtcNow,
                Details = $"Created booking reference: {refNumber}. Room: {room.RoomNumber} at {room.Hotel.Name}. Paid: ${totalAmount:F2}."
            };
            await _context.UserActivityLogs.AddAsync(activityLog);

            await _context.SaveChangesAsync();

            // 11. Send Mock Email Confirmation
            SendMockEmail(user.Email, user.Name, refNumber, room.Hotel.Name, room.RoomNumber, dto.CheckInDate, dto.CheckOutDate, totalAmount, paymentStatus);

            // Fetch details for response
            var fullBooking = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .Include(b => b.Payments)
                .Include(b => b.History)
                .FirstAsync(b => b.Id == booking.Id);

            return _mapper.Map<BookingDetailDto>(fullBooking);
        }

        public async Task<IEnumerable<BookingDto>> GetUserBookingHistoryAsync(int userId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return _mapper.Map<List<BookingDto>>(bookings);
        }

        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return _mapper.Map<List<BookingDto>>(bookings);
        }

        public async Task<BookingDetailDto?> GetBookingByIdAsync(int id, int userId, string role)
        {
            var query = _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .Include(b => b.Payments)
                .Include(b => b.History)
                .AsQueryable();

            if (role != "Admin")
            {
                query = query.Where(b => b.UserId == userId);
            }

            var booking = await query.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return null;

            return _mapper.Map<BookingDetailDto>(booking);
        }

        public async Task<bool> CancelBookingAsync(int id, int userId, string role)
        {
            var query = _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .AsQueryable();

            if (role != "Admin")
            {
                query = query.Where(b => b.UserId == userId);
            }

            var booking = await query.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null || booking.BookingStatus == "Cancelled")
            {
                return false;
            }

            // Update Status
            booking.BookingStatus = "Cancelled";
            _bookingRepo.Update(booking);

            // Add Audit History
            var history = new BookingHistory
            {
                BookingId = booking.Id,
                Action = "Cancelled",
                ActionDate = DateTime.UtcNow,
                Details = $"Booking reference {booking.ReferenceNumber} cancelled by {(role == "Admin" ? "Administrator" : "Customer")}."
            };
            await _context.BookingHistories.AddAsync(history);

            // Refund mock payment if it was successful
            var successfulPayment = await _context.Payments
                .Where(p => p.BookingId == id && p.Status == "Success")
                .OrderByDescending(p => p.PaymentDate)
                .FirstOrDefaultAsync();

            if (successfulPayment != null)
            {
                var refund = new Payment
                {
                    BookingId = id,
                    Amount = -successfulPayment.Amount,
                    PaymentDate = DateTime.UtcNow,
                    TransactionReference = "REF-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(),
                    Status = "Refunded"
                };
                await _paymentRepo.AddAsync(refund);
            }

            // Log activity
            var activityLog = new UserActivityLog
            {
                UserId = role == "Admin" ? null : userId,
                Action = "Booking Cancellation",
                Timestamp = DateTime.UtcNow,
                Details = $"Cancelled booking: {booking.ReferenceNumber}. Room: {booking.Room.RoomNumber} at {booking.Room.Hotel.Name}."
            };
            await _context.UserActivityLogs.AddAsync(activityLog);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<OfferDto?> ValidateCouponAsync(string code)
        {
            var offer = await _context.Offers
                .FirstOrDefaultAsync(o => o.CouponCode == code && 
                                          o.IsActive && 
                                          o.StartDate <= DateTime.UtcNow && 
                                          o.EndDate >= DateTime.UtcNow);

            if (offer == null) return null;

            return _mapper.Map<OfferDto>(offer);
        }

        private void SendMockEmail(
            string toEmail, 
            string name, 
            string refNumber, 
            string hotelName, 
            string roomNumber, 
            DateTime checkIn, 
            DateTime checkOut, 
            decimal total,
            string paymentStatus)
        {
            // Simple visual separation in server output
            Console.WriteLine("=============================================================================");
            Console.WriteLine($"[EMAIL SIMULATOR] Email sent to {toEmail}");
            Console.WriteLine($"Subject: Booking Confirmation - Ref: {refNumber}");
            Console.WriteLine("-----------------------------------------------------------------------------");
            Console.WriteLine($"Dear {name},");
            Console.WriteLine($"Thank you for booking with us. Your reservation at '{hotelName}' is confirmed.");
            Console.WriteLine($"Reference:   {refNumber}");
            Console.WriteLine($"Room:        {roomNumber}");
            Console.WriteLine($"Check-In:    {checkIn:yyyy-MM-dd}");
            Console.WriteLine($"Check-Out:   {checkOut:yyyy-MM-dd}");
            Console.WriteLine($"Nights:      {(checkOut.Date - checkIn.Date).Days}");
            Console.WriteLine($"Paid:        ${total:F2} (Payment Status: {paymentStatus})");
            Console.WriteLine("Enjoy your stay!");
            Console.WriteLine("=============================================================================");
        }
    }
}
