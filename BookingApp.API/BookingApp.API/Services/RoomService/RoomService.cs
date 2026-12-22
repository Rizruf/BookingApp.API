using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Room;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.API.Services.RoomService
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;

        public RoomService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RoomResponseDto?> CreateRoomAsync(CreateRoomRequestDto requestRoom)
        {
            var hotelExist = await _context.Hotels.AnyAsync(h => h.Id == requestRoom.HotelId);

            if (!hotelExist) return null;

            var room = new Room(
                type: requestRoom.Type,
                price: requestRoom.Price,
                description: requestRoom.Description,
                sleepingPlaces: requestRoom.SleepingPlaces,
                hotelId: requestRoom.HotelId
                );

            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();

            return new RoomResponseDto
            {
                Id = room.Id,
                Type = room.Type,
                Price = room.Price,
                Description = room.Description,
                SleepingPlaces = room.SleepingPlaces,
                HotelId = room.HotelId
            };
        }

        public async Task<PagedResult<RoomResponseDto>> GetRoomsAsync
         (int page = 1,
          int pageSize = 20,
          string? sortBy = null,
          bool descending = false,
          int? hotelId = null)

        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            IQueryable<Room> query = _context.Rooms.AsNoTracking();

            if (hotelId.HasValue)
                query = query.Where(r => r.HotelId == hotelId.Value);

            query = sortBy?.ToLowerInvariant() switch
            {
                "price" => descending ? query.OrderByDescending(r => r.Price) : query.OrderBy(r => r.Price),
                "type" => descending ? query.OrderByDescending(r => r.Type) : query.OrderBy(r => r.Type),
                _ => descending ? query.OrderByDescending(r => r.Id) : query.OrderBy(r => r.Id)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Type = r.Type,
                    Price = r.Price,
                    Description = r.Description,
                    SleepingPlaces = r.SleepingPlaces,
                    HotelId = r.HotelId
                })
                .ToListAsync();

            return new PagedResult<RoomResponseDto>(items, page, pageSize, totalCount);
        }

        public async Task<RoomResponseDto?> GetRoomByIdAsync(int id)
        {
            var room = await _context.Rooms
                             .Select(room => new RoomResponseDto
                             {
                                 Id = room.Id,
                                 Type = room.Type,
                                 Price = room.Price,
                                 Description = room.Description,
                                 SleepingPlaces = room.SleepingPlaces,
                                 HotelId = room.HotelId

                             }).FirstOrDefaultAsync(x => x.Id == id);
            return room;
        }

        public async Task<bool> DeleteRoomByIdAsync(int id)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id);
            if (room == null) return false;

            var hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);
            if (hasBookings)
                throw new InvalidOperationException("Cannot delete room with existing bookings.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<RoomResponseDto?> UpdateRoomAsync(int id, UpdateRoomRequestDto requestUpdateRoom)
        {
            var hotelExist = await _context.Hotels.AnyAsync(h => h.Id == requestUpdateRoom.HotelId);

            if (!hotelExist) return null;

            var room = await _context.Rooms.FirstOrDefaultAsync(x => x.Id == id);

            if (room == null) return null;

            room.Update(
                requestUpdateRoom.Type,
                requestUpdateRoom.Price,
                requestUpdateRoom.Description,
                requestUpdateRoom.SleepingPlaces,
                requestUpdateRoom.HotelId
                );

            await _context.SaveChangesAsync();

            return new RoomResponseDto
            {
                Id = room.Id,
                Type = room.Type,
                Price = room.Price,
                Description = room.Description,
                SleepingPlaces = room.SleepingPlaces,
                HotelId = room.HotelId
            };
        }
    }
}
