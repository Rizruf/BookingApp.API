using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Guest;
using BookingApp.API.DTOs.Hotel;

namespace BookingApp.API.Services.HotelService
{
    public interface IHotelService
    {
        Task<HotelResponseDto> CreateHotelAsync(CreateHotelRequestDto requestHotel);
        Task<List<HotelResponseDto>> GetHotelsAsync();
        Task<HotelResponseDto?> GetHotelByIdAsync(int id);
        Task<bool> DeleteHotelByIdAsync(int id);
        Task<HotelResponseDto?> UpdateHotelAsync(int id, UpdateHotelRequestDto requestUpdateHotel);
    }
}
