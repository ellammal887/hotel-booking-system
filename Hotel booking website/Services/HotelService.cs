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
    public class HotelService : IHotelService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Hotel> _hotelRepo;
        private readonly IGenericRepository<Amenity> _amenityRepo;
        private readonly IMapper _mapper;

        public HotelService(
            ApplicationDbContext context,
            IGenericRepository<Hotel> hotelRepo,
            IGenericRepository<Amenity> amenityRepo,
            IMapper mapper)
        {
            _context = context;
            _hotelRepo = hotelRepo;
            _amenityRepo = amenityRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HotelDto>> SearchHotelsAsync(
            string? location,
            string? hotelName,
            decimal? minPrice,
            decimal? maxPrice,
            string? roomType,
            int? rating,
            List<int>? amenityIds)
        {
            var query = _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .AsQueryable();

            // Filter by Location (City, State, Country)
            if (!string.IsNullOrWhiteSpace(location))
            {
                location = location.Trim().ToLower();
                query = query.Where(h =>
                    h.City.ToLower().Contains(location) ||
                    h.State.ToLower().Contains(location) ||
                    h.Country.ToLower().Contains(location) ||
                    h.Address.ToLower().Contains(location));
            }

            // Filter by Hotel Name
            if (!string.IsNullOrWhiteSpace(hotelName))
            {
                hotelName = hotelName.Trim().ToLower();
                query = query.Where(h => h.Name.ToLower().Contains(hotelName));
            }

            // Filter by Rating
            if (rating.HasValue)
            {
                query = query.Where(h => h.Rating >= rating.Value);
            }

            // Filter by Room Type
            if (!string.IsNullOrWhiteSpace(roomType))
            {
                roomType = roomType.Trim().ToLower();
                query = query.Where(h => h.Rooms.Any(r => r.RoomType.ToLower() == roomType && r.IsAvailable));
            }

            // Filter by Price Range
            if (minPrice.HasValue)
            {
                query = query.Where(h => h.Rooms.Any(r => r.PricePerNight >= minPrice.Value && r.IsAvailable));
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(h => h.Rooms.Any(r => r.PricePerNight <= maxPrice.Value && r.IsAvailable));
            }

            // Filter by Amenities (must have ALL selected amenities)
            if (amenityIds != null && amenityIds.Any())
            {
                foreach (var amId in amenityIds)
                {
                    query = query.Where(h => h.HotelAmenities.Any(ha => ha.AmenityId == amId));
                }
            }

            var hotels = await query.ToListAsync();

            // Map and return
            var hotelDtos = _mapper.Map<List<HotelDto>>(hotels);

            // Double check: if price filter is applied, we want to filter the DTOs
            // to display the min price from the matching rooms. AutoMapper handled min price,
            // but we can adjust it if necessary.
            return hotelDtos;
        }

        public async Task<HotelDetailDto?> GetHotelByIdAsync(int id)
        {
            var hotel = await _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .Include(h => h.Reviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return null;

            return _mapper.Map<HotelDetailDto>(hotel);
        }

        public async Task<HotelDto> CreateHotelAsync(CreateHotelDto dto)
        {
            var hotel = _mapper.Map<Hotel>(dto);
            hotel.Rating = 5.00m; // Default starting rating

            await _hotelRepo.AddAsync(hotel);
            await _hotelRepo.SaveAsync();

            // Save Amenities
            if (dto.AmenityIds != null && dto.AmenityIds.Any())
            {
                foreach (var amenityId in dto.AmenityIds)
                {
                    var hotelAmenity = new HotelAmenity
                    {
                        HotelId = hotel.Id,
                        AmenityId = amenityId
                    };
                    await _context.HotelAmenities.AddAsync(hotelAmenity);
                }
                await _context.SaveChangesAsync();
            }

            // Fetch created hotel with navigation properties for return
            var createdHotel = await _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .FirstAsync(h => h.Id == hotel.Id);

            return _mapper.Map<HotelDto>(createdHotel);
        }

        public async Task<HotelDto?> UpdateHotelAsync(int id, UpdateHotelDto dto)
        {
            var hotel = await _context.Hotels
                .Include(h => h.HotelAmenities)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null) return null;

            _mapper.Map(dto, hotel);
            _hotelRepo.Update(hotel);

            // Update Amenities
            var existingAmenities = _context.HotelAmenities.Where(ha => ha.HotelId == id);
            _context.HotelAmenities.RemoveRange(existingAmenities);

            if (dto.AmenityIds != null && dto.AmenityIds.Any())
            {
                foreach (var amenityId in dto.AmenityIds)
                {
                    var hotelAmenity = new HotelAmenity
                    {
                        HotelId = hotel.Id,
                        AmenityId = amenityId
                    };
                    await _context.HotelAmenities.AddAsync(hotelAmenity);
                }
            }

            await _context.SaveChangesAsync();

            var updatedHotel = await _context.Hotels
                .Include(h => h.Rooms)
                .Include(h => h.HotelAmenities)
                .ThenInclude(ha => ha.Amenity)
                .FirstAsync(h => h.Id == id);

            return _mapper.Map<HotelDto>(updatedHotel);
        }

        public async Task<bool> DeleteHotelAsync(int id)
        {
            var hotel = await _hotelRepo.GetByIdAsync(id);
            if (hotel == null) return false;

            _hotelRepo.Delete(hotel);
            await _hotelRepo.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<AmenityDto>> GetAllAmenitiesAsync()
        {
            var amenities = await _amenityRepo.GetAllAsync();
            return _mapper.Map<List<AmenityDto>>(amenities);
        }
    }
}
