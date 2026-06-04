using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Services
{
    public interface IHotelService
    {
        Task<IEnumerable<HotelDto>> SearchHotelsAsync(string? location, string? hotelName, decimal? minPrice, decimal? maxPrice, string? roomType, int? rating, List<int>? amenityIds);
        Task<HotelDetailDto?> GetHotelByIdAsync(int id);
        Task<HotelDto> CreateHotelAsync(CreateHotelDto dto);
        Task<HotelDto?> UpdateHotelAsync(int id, UpdateHotelDto dto);
        Task<bool> DeleteHotelAsync(int id);
        Task<IEnumerable<AmenityDto>> GetAllAmenitiesAsync();
    }
}
