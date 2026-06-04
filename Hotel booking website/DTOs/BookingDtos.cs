using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string HotelCity { get; set; } = string.Empty;
        public string HotelImageUrl { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty;
    }

    public class CreateBookingDto
    {
        [Required]
        public int RoomId { get; set; }
        
        [Required]
        public DateTime CheckInDate { get; set; }
        
        [Required]
        public DateTime CheckOutDate { get; set; }
        
        [Required]
        [Range(1, 10)]
        public int NumberOfGuests { get; set; }
        
        public string? CouponCode { get; set; }
        
        [Required]
        public string CardNumber { get; set; } = string.Empty;
        [Required]
        public string CardHolderName { get; set; } = string.Empty;
        [Required]
        public string ExpiryDate { get; set; } = string.Empty;
        [Required]
        public string Cvv { get; set; } = string.Empty;
    }

    public class BookingHistoryDto
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; }
        public string? Details { get; set; }
    }

    public class BookingDetailDto : BookingDto
    {
        public List<BookingHistoryDto> History { get; set; } = new List<BookingHistoryDto>();
        public string TransactionReference { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
    }
}
