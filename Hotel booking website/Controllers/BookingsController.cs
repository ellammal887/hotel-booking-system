using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingApi.DTOs;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<BookingDetailDto>> CreateBooking([FromBody] CreateBookingDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized("User ID claim not found in token.");

            int userId = int.Parse(userIdClaim);

            try
            {
                var booking = await _bookingService.CreateBookingAsync(userId, dto);
                if (booking == null) return BadRequest("Could not complete booking.");
                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookingHistory()
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            int userId = int.Parse(userIdClaim);
            var history = await _bookingService.GetUserBookingHistoryAsync(userId);
            return Ok(history);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDetailDto>> GetBooking(int id)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(roleClaim)) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var booking = await _bookingService.GetBookingByIdAsync(id, userId, roleClaim);
            if (booking == null) return NotFound("Booking not found or access denied.");

            return Ok(booking);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(roleClaim)) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var success = await _bookingService.CancelBookingAsync(id, userId, roleClaim);
            if (!success) return BadRequest("Unable to cancel booking (already cancelled or access denied).");

            return Ok(new { Message = "Booking cancelled successfully and refund processed." });
        }
    }
}
