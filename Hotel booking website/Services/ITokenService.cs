using HotelBookingApi.Models;

namespace HotelBookingApi.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
