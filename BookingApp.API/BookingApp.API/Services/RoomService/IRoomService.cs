using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Room;

namespace BookingApp.API.Services.RoomService
{
    public interface IRoomService
    {
        Task<RoomResponseDto?> CreateRoomAsync(CreateRoomRequestDto requestRoom);

        Task<PagedResult<RoomResponseDto>> GetRoomsAsync
        (int page = 1,
        int pageSize = 20,
        string? sortBy = null,
        bool descending = false,
        int? hotelId = null);

        Task<RoomResponseDto?> GetRoomByIdAsync(int id);
        Task<bool> DeleteRoomByIdAsync(int id);
        Task<RoomResponseDto?> UpdateRoomAsync(int id, UpdateRoomRequestDto requestUpdateRoom);
    }
}
