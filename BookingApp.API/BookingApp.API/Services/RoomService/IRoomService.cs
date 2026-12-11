using BookingApp.API.DTOs.Guest;
using BookingApp.API.DTOs.Hotel;
using BookingApp.API.DTOs.Rooms;

namespace BookingApp.API.Services.RoomService
{
    public interface IRoomService
    {
        Task<RoomResponseDto> CreateRoomAsync(CreateRoomRequestDto requestRoom);
        Task<List<RoomResponseDto>> GetRoomsAsync();
        Task<RoomResponseDto?> GetRoomByIdAsync(int id);
        Task<bool> DeleteRoomByIdAsync(int id);
        Task<RoomResponseDto?> UpdateRoomAsync(int id, UpdateRoomRequestDto requestUpdateRoom);
    }
}
