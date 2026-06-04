using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.DTOs
{
    public class AmenityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
    }

    public class HotelDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        public List<string> Amenities { get; set; } = new List<string>();
        public decimal MinPrice { get; set; }
    }

    public class HotelDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        public List<AmenityDto> Amenities { get; set; } = new List<AmenityDto>();
        public List<RoomDto> Rooms { get; set; } = new List<RoomDto>();
        public List<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
    }

    public class CreateHotelDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string Address { get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string State { get; set; } = string.Empty;
        [Required]
        public string Country { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
        public List<int> AmenityIds { get; set; } = new List<int>();
    }

    public class UpdateHotelDto : CreateHotelDto
    {
        public decimal Rating { get; set; }
    }
}
