using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Guest;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.API.Services.GuestService
{
    public class GuestService : IGuestService
    {
        private readonly AppDbContext _context;

        public GuestService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GuestResponseDto> CreateGuestAsync(CreateGuestRequestDto requestGuest)
        {
            var guest = new Guest(
                name: requestGuest.Name,
                surname: requestGuest.Surname,
                phoneNumber: requestGuest.PhoneNumber,
                gender: requestGuest.Gender);

            await _context.Guests.AddAsync(guest);
            await _context.SaveChangesAsync();

            return new GuestResponseDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Surname = guest.Surname,
                PhoneNumber = guest.PhoneNumber,
                Gender = guest.Gender
            };
        }

        public async Task<PagedResult<GuestResponseDto>> GetGuestsAsync
         (int page = 1,
          int pageSize = 20,
          string? sortBy = null,
          bool descending = false)

        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100;

            IQueryable<Guest> query = _context.Guests.AsNoTracking();

            query = sortBy?.ToLowerInvariant() switch
            {
                "name" => descending ? query.OrderByDescending(g => g.Name) : query.OrderBy(g => g.Name),
                "surname" => descending ? query.OrderByDescending(g => g.Surname) : query.OrderBy(g => g.Surname),
                _ => descending ? query.OrderByDescending(g => g.Id) : query.OrderBy(g => g.Id)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GuestResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Surname = g.Surname,
                    PhoneNumber = g.PhoneNumber,
                    Gender = g.Gender
                })
                .ToListAsync();

            return new PagedResult<GuestResponseDto>(items, page, pageSize, totalCount);
        }

        public async Task<GuestResponseDto?> GetGuestByIdAsync(int id)
        {
            var guest = await _context.Guests
                               .Select(guest => new GuestResponseDto
                               {
                                   Id = guest.Id,
                                   Name = guest.Name,
                                   Surname = guest.Surname,
                                   PhoneNumber = guest.PhoneNumber,
                                   Gender = guest.Gender

                               }).FirstOrDefaultAsync(x => x.Id == id);

            return guest;
        }

        public async Task<bool> DeleteGuestByIdAsync(int id)
        {
            var guest = await _context.Guests.FirstOrDefaultAsync(x => x.Id == id);
            if (guest == null) return false;

            var hasBookings = await _context.Bookings.AnyAsync(b => b.GuestId == id);
            if (hasBookings)
                throw new InvalidOperationException("Cannot delete guest with existing bookings.");

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<GuestResponseDto?> UpdateGuestAsync(int id, UpdateGuestRequestDto requestUpdateGuest)
        {
            var guest = await _context.Guests.FirstOrDefaultAsync(x => x.Id == id);

            if(guest == null) return null;

            guest.Update(
                requestUpdateGuest.Name,
                requestUpdateGuest.Surname,
                requestUpdateGuest.PhoneNumber,
                requestUpdateGuest.Gender
                );

            await _context.SaveChangesAsync();

            return new GuestResponseDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Surname = guest.Surname,
                PhoneNumber = guest.PhoneNumber,
                Gender = guest.Gender
            };

        }
    }
}
