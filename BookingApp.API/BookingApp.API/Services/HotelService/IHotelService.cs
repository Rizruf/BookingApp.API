using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;

namespace BookingApp.API.Services.HotelService
{
    public interface IHotelService
    {
        Task<HotelResponseDto> CreateHotelAsync(CreateHotelRequestDto requestHotel);
        Task<PagedResult<HotelResponseDto>> GetHotelsAsync(int page = 1, int pageSize = 20, string? sortBy = null, bool descending = false);
        Task<HotelResponseDto?> GetHotelByIdAsync(int id);
        Task<bool> DeleteHotelByIdAsync(int id);
        Task<HotelResponseDto?> UpdateHotelAsync(int id, UpdateHotelRequestDto requestUpdateHotel);
    }
}
