using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CreateRoomDto
    {
        [Required]
        public int HotelId { get; set; }
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        public string RoomType { get; set; } = string.Empty;
        [Required]
        [Range(1, 10)]
        public int Capacity { get; set; }
        [Required]
        [Range(1, 10000)]
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? ImageUrl { get; set; }
    }

    public class UpdateRoomDto : CreateRoomDto
    {
    }
}
