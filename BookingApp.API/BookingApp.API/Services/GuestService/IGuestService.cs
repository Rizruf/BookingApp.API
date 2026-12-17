using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Guest;

namespace BookingApp.API.Services.GuestService
{
    public interface IGuestService
    {
        Task<GuestResponseDto> CreateGuestAsync(CreateGuestRequestDto requestGuest);
        Task<PagedResult<GuestResponseDto>> GetGuestsAsync(int page = 1, int pageSize = 20, string? sortBy = null, bool descending = false);
        Task<GuestResponseDto?> GetGuestByIdAsync(int id);
        Task<bool> DeleteGuestByIdAsync(int id);
        Task<GuestResponseDto?> UpdateGuestAsync(int id, UpdateGuestRequestDto requestUpdateGuest);
    }
}
