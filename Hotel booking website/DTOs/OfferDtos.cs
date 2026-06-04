using System;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingApi.DTOs
{
    public class OfferDto
    {
        public int Id { get; set; }
        public string CampaignName { get; set; } = string.Empty;
        public string CouponCode { get; set; } = string.Empty;
        public decimal DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateOfferDto
    {
        [Required]
        public string CampaignName { get; set; } = string.Empty;
        
        [Required]
        public string CouponCode { get; set; } = string.Empty;
        
        [Required]
        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
