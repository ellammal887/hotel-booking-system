using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingApi.DTOs;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelsController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HotelDto>>> GetHotels(
            [FromQuery] string? location,
            [FromQuery] string? name,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? roomType,
            [FromQuery] int? rating,
            [FromQuery] List<int>? amenityIds)
        {
            var hotels = await _hotelService.SearchHotelsAsync(location, name, minPrice, maxPrice, roomType, rating, amenityIds);
            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDetailDto>> GetHotel(int id)
        {
            var hotel = await _hotelService.GetHotelByIdAsync(id);
            if (hotel == null)
            {
                return NotFound("Hotel not found.");
            }
            return Ok(hotel);
        }

        [HttpGet("amenities")]
        public async Task<ActionResult<IEnumerable<AmenityDto>>> GetAmenities()
        {
            var amenities = await _hotelService.GetAllAmenitiesAsync();
            return Ok(amenities);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HotelDto>> CreateHotel([FromBody] CreateHotelDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _hotelService.CreateHotelAsync(dto);
            return CreatedAtAction(nameof(GetHotel), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<HotelDto>> UpdateHotel(int id, [FromBody] UpdateHotelDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _hotelService.UpdateHotelAsync(id, dto);
            if (updated == null)
            {
                return NotFound("Hotel not found.");
            }
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var success = await _hotelService.DeleteHotelAsync(id);
            if (!success)
            {
                return NotFound("Hotel not found.");
            }
            return NoContent();
        }
    }
}
