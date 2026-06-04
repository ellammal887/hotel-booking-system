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
    public class RoomsController : ControllerBase
    {
        private readonly IGenericRepository<Room> _roomRepo;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public RoomsController(
            IGenericRepository<Room> roomRepo,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _roomRepo = roomRepo;
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("hotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<RoomDto>>> GetRoomsByHotel(int hotelId)
        {
            var rooms = await _context.Rooms
                .Include(r => r.Hotel)
                .Where(r => r.HotelId == hotelId)
                .ToListAsync();

            return Ok(_mapper.Map<List<RoomDto>>(rooms));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                return NotFound("Room not found.");
            }

            return Ok(_mapper.Map<RoomDto>(room));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoomDto>> CreateRoom([FromBody] CreateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var hotelExists = await _context.Hotels.AnyAsync(h => h.Id == dto.HotelId);
            if (!hotelExists) return BadRequest("Hotel not found.");

            var room = _mapper.Map<Room>(dto);
            await _roomRepo.AddAsync(room);
            await _roomRepo.SaveAsync();

            var created = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstAsync(r => r.Id == room.Id);

            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, _mapper.Map<RoomDto>(created));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<RoomDto>> UpdateRoom(int id, [FromBody] UpdateRoomDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound("Room not found.");

            _mapper.Map(dto, room);
            _roomRepo.Update(room);
            await _roomRepo.SaveAsync();

            var updated = await _context.Rooms
                .Include(r => r.Hotel)
                .FirstAsync(r => r.Id == id);

            return Ok(_mapper.Map<RoomDto>(updated));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _roomRepo.GetByIdAsync(id);
            if (room == null) return NotFound("Room not found.");

            _roomRepo.Delete(room);
            await _roomRepo.SaveAsync();
            return NoContent();
        }
    }
}
