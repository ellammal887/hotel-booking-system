using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;
using HotelBookingApi.Repositories;
using HotelBookingApi.Data;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IGenericRepository<Wishlist> _wishlistRepo;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public WishlistController(
            IGenericRepository<Wishlist> wishlistRepo,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _wishlistRepo = wishlistRepo;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetWishlist()
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var wishlist = await _context.Wishlists
                .Include(w => w.Hotel)
                .ThenInclude(h => h.Rooms)
                .Include(w => w.Hotel)
                .ThenInclude(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .Select(w => w.Hotel)
                .ToListAsync();

            return Ok(_mapper.Map<List<HotelDto>>(wishlist));
        }

        [HttpPost("{hotelId}")]
        public async Task<IActionResult> AddToWishlist(int hotelId)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var hotelExists = await _context.Hotels.AnyAsync(h => h.Id == hotelId);
            if (!hotelExists) return NotFound("Hotel not found.");

            var alreadyExists = await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.HotelId == hotelId);

            if (alreadyExists)
            {
                return BadRequest("Hotel is already in your wishlist.");
            }

            var item = new Wishlist
            {
                UserId = userId,
                HotelId = hotelId,
                AddedAt = DateTime.UtcNow
            };

            await _wishlistRepo.AddAsync(item);
            await _wishlistRepo.SaveAsync();

            return Ok(new { Message = "Hotel added to wishlist successfully." });
        }

        [HttpDelete("{hotelId}")]
        public async Task<IActionResult> RemoveFromWishlist(int hotelId)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();
            int userId = int.Parse(userIdClaim);

            var item = await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.HotelId == hotelId);

            if (item == null)
            {
                return NotFound("Hotel is not in your wishlist.");
            }

            _wishlistRepo.Delete(item);
            await _wishlistRepo.SaveAsync();

            return Ok(new { Message = "Hotel removed from wishlist successfully." });
        }
    }
}
