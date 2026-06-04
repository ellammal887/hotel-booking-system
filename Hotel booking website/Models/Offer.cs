using System;

namespace HotelBookingApi.Models
{
    public class Offer
    {
        public int Id { get; set; }
        public string CampaignName { get; set; } = string.Empty;
        public string CouponCode { get; set; } = string.Empty;
        public decimal DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
