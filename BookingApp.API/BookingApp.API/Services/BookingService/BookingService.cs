using BookingApp.API.DTOs.Booking;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.API.Services.BookingService
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BookingResponseDto?> CreateBookingAsync(CreateBookingRequestDto requestBooking)
        {

            var roomExists = await _context.Rooms.AnyAsync(r => r.Id == requestBooking.RoomId);

            if (!roomExists) return null;

            var guestExists = await _context.Guests.AnyAsync(g => g.Id == requestBooking.GuestId);

            if (!guestExists) return null;

            var isOverlapping = await _context.Bookings
                                      .AnyAsync(b => b.RoomId == requestBooking.RoomId
                                      && requestBooking.CheckIn < b.CheckOut
                                      && b.CheckIn < requestBooking.CheckOut);

            if (isOverlapping) return null;

            var booking = new Booking(
                checkIn: requestBooking.CheckIn,
                checkOut: requestBooking.CheckOut,
                guestId: requestBooking.GuestId,
                roomId: requestBooking.RoomId);

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();

            return new BookingResponseDto
            {
                Id = booking.Id,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                GuestId = booking.GuestId,
                RoomId = booking.RoomId
            };
        }

        public async Task<List<BookingResponseDto>> GetBookingsAsync()
        {
            var bookings = await _context.Bookings
                            .Select(booking => new BookingResponseDto
                            {
                                Id = booking.Id,
                                CheckIn = booking.CheckIn,
                                CheckOut = booking.CheckOut,
                                GuestId = booking.GuestId,
                                RoomId = booking.RoomId

                            }).ToListAsync();

            return bookings;
        }

        public async Task<BookingResponseDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings
                            .Select(booking => new BookingResponseDto
                            {
                                Id = booking.Id,
                                CheckIn = booking.CheckIn,
                                CheckOut = booking.CheckOut,
                                GuestId = booking.GuestId,
                                RoomId = booking.RoomId

                            }).FirstOrDefaultAsync(x => x.Id == id);

            return booking;
        }

        public async Task<bool> DeleteBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null) return false;

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<BookingResponseDto?> UpdateBookingAsync(int id, UpdateBookingRequestDto requestUpdateBooking)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(x => x.Id == id);

            if (booking == null) return null;

            var roomExists = await _context.Rooms.AnyAsync(r => r.Id == requestUpdateBooking.RoomId);

            if (!roomExists) throw new InvalidOperationException("Room with this Id does not exist.");

            var guestExists = await _context.Guests.AnyAsync(g => g.Id == requestUpdateBooking.GuestId);

            if (!guestExists) throw new InvalidOperationException("Guest with this Id does not exist.");

            var isOverlapping = await _context.Bookings
                .AnyAsync(b => b.Id != id
                    && b.RoomId == requestUpdateBooking.RoomId
                    && requestUpdateBooking.CheckIn < b.CheckOut
                    && b.CheckIn < requestUpdateBooking.CheckOut);

            if (isOverlapping) return null;

            booking.Update(
                requestUpdateBooking.CheckIn,
                requestUpdateBooking.CheckOut,
                requestUpdateBooking.GuestId,
                requestUpdateBooking.RoomId
            );

            await _context.SaveChangesAsync();

            return new BookingResponseDto
            {
                Id = booking.Id,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                GuestId = booking.GuestId,
                RoomId = booking.RoomId
            };
        }
    }
}
