using BookingApp.API.DTOs.Booking;
using BookingApp.API.Services.BookingService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    /// <summary>
    /// Контроллер для управления бронированиями.
    /// </summary>
    [ApiController]
    [Route("api/booking")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Создаёт новое бронирование с проверкой пересечения дат.
        /// </summary>
        /// <param name="bookingRequest">Данные нового бронирования.</param>
        /// <returns>Созданное бронирование.</returns>
        [HttpPost]
        public async Task<ActionResult<BookingResponseDto>> CreateBooking([FromBody] CreateBookingRequestDto bookingRequest)
        {
            var response = await _bookingService.CreateBookingAsync(bookingRequest);

            if (response == null) return BadRequest("Room or guest does not exist, or dates overlap.");

            return Ok(response);
        }

        /// <summary>
        /// Возвращает список всех бронирований.
        /// </summary>
        /// <returns>Список бронирований.</returns>
        [HttpGet]
        public async Task<ActionResult<List<BookingResponseDto>>> GetBooking()
        {
            var response = await _bookingService.GetBookingsAsync();
            return response;
        }

        /// <summary>
        /// Возвращает бронирование по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор бронирования.</param>
        /// <returns>Бронирование или 404, если не найдено.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingResponseDto?>> GetBookingByIdAsync(int id)
        {
            var response = await _bookingService.GetBookingByIdAsync(id);
            if (response == null) return NotFound();
            return response;
        }

        /// <summary>
        /// Удаляет бронирование по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор бронирования.</param>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBookingByIdAsync(int id)
        {
            var response = await _bookingService.DeleteBookingByIdAsync(id);
            if (response) return NoContent();
            return NotFound();
        }

        /// <summary>
        /// Обновляет данные существующего бронирования.
        /// </summary>
        /// <param name="id">Идентификатор бронирования.</param>
        /// <param name="bookingRequest">Новые данные бронирования.</param>
        /// <returns>Обновлённое бронирование или 404, если не найдено.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingResponseDto>> UpdateBookingAsync(int id, [FromBody] UpdateBookingRequestDto bookingRequest)
        {
            var response = await _bookingService.UpdateBookingAsync(id, bookingRequest);
            if (response == null) return NotFound();
            return Ok(response);
        }
    }
}