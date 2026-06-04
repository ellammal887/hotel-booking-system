using System.Threading.Tasks;
using HotelBookingApi.DTOs;

namespace HotelBookingApi.Services
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }
}
