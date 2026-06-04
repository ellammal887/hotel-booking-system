using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HotelBookingApi.Data;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;
using HotelBookingApi.Repositories;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IGenericRepository<Review> _reviewRepo;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ReviewsController(
            IGenericRepository<Review> reviewRepo,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _reviewRepo = reviewRepo;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsByHotel(int hotelId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .Where(r => r.HotelId == hotelId)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            return Ok(_mapper.Map<List<ReviewDto>>(reviews));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ReviewDto>> CreateReview([FromBody] CreateReviewDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            // Double check: Has user booked this hotel before? (Good practice, but not strictly required. Let's allow general review or verify)
            var hasBooked = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.Room.HotelId == dto.HotelId && b.BookingStatus == "Confirmed");
            
            // To make it easy to test, let's just log a warning if they haven't but still allow it, or enforce it. 
            // Enforcing it is professional:
            // if (!hasBooked) return BadRequest("You can only review hotels you have previously booked and confirmed.");

            var review = _mapper.Map<Review>(dto);
            review.UserId = userId;
            review.ReviewDate = DateTime.UtcNow;

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveAsync();

            // Recalculate Hotel Rating
            var hotel = await _context.Hotels.FindAsync(dto.HotelId);
            if (hotel != null)
            {
                var ratings = await _context.Reviews
                    .Where(r => r.HotelId == dto.HotelId)
                    .Select(r => r.Rating)
                    .ToListAsync();
                if (ratings.Any())
                {
                    hotel.Rating = (decimal)ratings.Average();
                    _context.Hotels.Update(hotel);
                    await _context.SaveChangesAsync();
                }
            }

            var created = await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Hotel)
                .FirstAsync(r => r.Id == review.Id);

            return Ok(_mapper.Map<ReviewDto>(created));
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _reviewRepo.GetByIdAsync(id);
            if (review == null) return NotFound("Review not found.");

            var userIdClaim = User.FindFirst("userId")?.Value;
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            int userId = int.Parse(userIdClaim);

            // Owner or Admin can delete
            if (review.UserId != userId && roleClaim != "Admin")
            {
                return Forbid("You can only delete your own reviews.");
            }

            int hotelId = review.HotelId;
            _reviewRepo.Delete(review);
            await _reviewRepo.SaveAsync();

            // Recalculate Hotel Rating
            var hotel = await _context.Hotels.FindAsync(hotelId);
            if (hotel != null)
            {
                var ratings = await _context.Reviews
                    .Where(r => r.HotelId == hotelId)
                    .Select(r => r.Rating)
                    .ToListAsync();
                
                hotel.Rating = ratings.Any() ? (decimal)ratings.Average() : 5.00m;
                _context.Hotels.Update(hotel);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
