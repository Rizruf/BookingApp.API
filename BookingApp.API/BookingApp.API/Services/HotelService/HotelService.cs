using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.API.Services.HotelService
{
    public class HotelService : IHotelService
    {
        private readonly AppDbContext _context;

        public HotelService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<HotelResponseDto> CreateHotelAsync(CreateHotelRequestDto requestHotel)
        {
            var hotel = new Hotel(
                title: requestHotel.Title,
                description: requestHotel.Description,
                rating: requestHotel.Rating,
                address: requestHotel.Address);

            await _context.Hotels.AddAsync(hotel);
            await _context.SaveChangesAsync();

            return new HotelResponseDto
            {
                Id = hotel.Id,
                Title = hotel.Title,
                Description = hotel.Description,
                Rating = hotel.Rating,
                Address = hotel.Address
            };
        }

        public async Task<PagedResult<HotelResponseDto>> GetHotelsAsync(
            int page = 1,
            int pageSize = 20,
            string? sortBy = null,
            bool descending = false)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            IQueryable<Hotel> query = _context.Hotels.AsNoTracking();

            query = sortBy?.ToLowerInvariant() switch
            {
                "title" => descending ? query.OrderByDescending(h => h.Title) : query.OrderBy(h => h.Title),
                "rating" => descending ? query.OrderByDescending(h => h.Rating) : query.OrderBy(h => h.Rating),
                _ => descending ? query.OrderByDescending(h => h.Id) : query.OrderBy(h => h.Id)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(hotel => new HotelResponseDto
                {
                    Id = hotel.Id,
                    Title = hotel.Title,
                    Description = hotel.Description,
                    Rating = hotel.Rating,
                    Address = hotel.Address
                })
                .ToListAsync();

            return new PagedResult<HotelResponseDto>(items, page, pageSize, totalCount);
        }

        public async Task<HotelResponseDto?> GetHotelByIdAsync(int id)
        {
            var hotel = await _context.Hotels
                            .Select(hotel => new HotelResponseDto
                            {
                                Id = hotel.Id,
                                Title = hotel.Title,
                                Description = hotel.Description,
                                Rating = hotel.Rating,
                                Address = hotel.Address

                            }).FirstOrDefaultAsync(x => x.Id == id);
            return hotel;
        }

        public async Task<bool> DeleteHotelByIdAsync(int id)
        {
            var hotel = await _context.Hotels.FirstOrDefaultAsync(x => x.Id == id);
            if (hotel == null) return false;

            var hasRooms = await _context.Rooms.AnyAsync(r => r.HotelId == id);
            if (hasRooms)
                throw new InvalidOperationException("Cannot delete hotel with existing rooms.");

            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<HotelResponseDto?> UpdateHotelAsync(int id, UpdateHotelRequestDto requestUpdateHotel)
        {
            var hotel = await _context.Hotels.FirstOrDefaultAsync(x => x.Id == id);

            if (hotel == null) return null;

            hotel.Update(
                requestUpdateHotel.Title,
                requestUpdateHotel.Description,
                requestUpdateHotel.Rating,
                requestUpdateHotel.Address
                );

            await _context.SaveChangesAsync();

            return new HotelResponseDto
            {
                Id = hotel.Id,
                Title = hotel.Title,
                Description = hotel.Description,
                Rating = hotel.Rating,
                Address = hotel.Address
            };
        }
    }
}
