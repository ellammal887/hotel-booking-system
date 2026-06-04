using AutoMapper;
using System.Linq;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mapping
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name));

            // Hotel Mapping
            CreateMap<Hotel, HotelDto>()
                .ForMember(dest => dest.Amenities, opt => opt.MapFrom(src => src.HotelAmenities.Select(ha => ha.Amenity.Name).ToList()))
                .ForMember(dest => dest.MinPrice, opt => opt.MapFrom(src => src.Rooms.Any() ? src.Rooms.Min(r => r.PricePerNight) : 0));
            CreateMap<Hotel, HotelDetailDto>()
                .ForMember(dest => dest.Amenities, opt => opt.MapFrom(src => src.HotelAmenities.Select(ha => ha.Amenity).ToList()));
            CreateMap<CreateHotelDto, Hotel>();
            CreateMap<UpdateHotelDto, Hotel>();

            // Amenity Mapping
            CreateMap<Amenity, AmenityDto>();

            // Room Mapping
            CreateMap<Room, RoomDto>()
                .ForMember(dest => dest.HotelName, opt => opt.MapFrom(src => src.Hotel.Name));
            CreateMap<CreateRoomDto, Room>();
            CreateMap<UpdateRoomDto, Room>();

            // Review Mapping
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.HotelName, opt => opt.MapFrom(src => src.Hotel.Name));
            CreateMap<CreateReviewDto, Review>();

            // Booking Mapping
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room.RoomNumber))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.Room.RoomType))
                .ForMember(dest => dest.HotelId, opt => opt.MapFrom(src => src.Room.HotelId))
                .ForMember(dest => dest.HotelName, opt => opt.MapFrom(src => src.Room.Hotel.Name))
                .ForMember(dest => dest.HotelCity, opt => opt.MapFrom(src => src.Room.Hotel.City))
                .ForMember(dest => dest.HotelImageUrl, opt => opt.MapFrom(src => src.Room.Hotel.ImageUrl ?? ""));
            
            CreateMap<Booking, BookingDetailDto>()
                .IncludeBase<Booking, BookingDto>()
                .ForMember(dest => dest.TransactionReference, opt => opt.MapFrom(src => src.Payments.OrderByDescending(p => p.PaymentDate).Select(p => p.TransactionReference).FirstOrDefault() ?? ""))
                .ForMember(dest => dest.PaymentStatus, opt => opt.MapFrom(src => src.Payments.OrderByDescending(p => p.PaymentDate).Select(p => p.Status).FirstOrDefault() ?? "Pending"));

            CreateMap<BookingHistory, BookingHistoryDto>();

            // Offer Mapping
            CreateMap<Offer, OfferDto>();
            CreateMap<CreateOfferDto, Offer>();
        }
    }
}
