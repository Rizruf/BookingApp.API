using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Common;

namespace BookingApp.API.Services.BookingService
{
    public interface IBookingService
    {
        Task<BookingResponseDto?> CreateBookingAsync(CreateBookingRequestDto requestBooking);

        Task<PagedResult<BookingResponseDto>> GetBookingsAsync
        (int page = 1,
         int pageSize = 20,
         string? sortBy = null,
         bool descending = false,
         int? roomId = null,
         int? guestId = null);

        Task<BookingResponseDto?> GetBookingByIdAsync(int id);  
        Task<bool> DeleteBookingByIdAsync(int id);
        Task<BookingResponseDto?> UpdateBookingAsync(int id, UpdateBookingRequestDto requestUpdateBooking);
    }
}
