using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Common;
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
        /// <response code="200">Бронирование успешно создано.</response>
        /// <response code="400">Комната или гость не существуют, либо даты пересекаются с другой бронью.</response>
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
        /// <response code="200">Список бронирований успешно получен.</response>
        [HttpGet]
        public async Task<ActionResult<PagedResult<BookingResponseDto>>> GetBooking
         ([FromQuery] int page = 1,
          [FromQuery] int pageSize = 20,
          [FromQuery] string? sortBy = null,
          [FromQuery] bool descending = false,
          [FromQuery] int? roomId = null,
          [FromQuery] int? guestId = null)

        {
            var response = await _bookingService.GetBookingsAsync(page, pageSize, sortBy, descending, roomId, guestId);
            return Ok(response);
        }

        /// <summary>
        /// Возвращает бронирование по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор бронирования.</param>
        /// <returns>Бронирование.</returns>
        /// <response code="200">Бронирование найдено.</response>
        /// <response code="404">Бронирование с указанным идентификатором не найдено.</response>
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
        /// <response code="204">Бронирование успешно удалено.</response>
        /// <response code="404">Бронирование с указанным идентификатором не найдено.</response>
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
        /// <returns>Обновлённое бронирование.</returns>
        /// <response code="200">Бронирование успешно обновлено.</response>
        /// <response code="404">Бронирование с указанным идентификатором не найдено.</response>
        /// <response code="409">Комната или гость не существуют, либо новые даты пересекаются с другой бронью.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingResponseDto>> UpdateBookingAsync(int id, [FromBody] UpdateBookingRequestDto bookingRequest)
        {
            var response = await _bookingService.UpdateBookingAsync(id, bookingRequest);

            if (response == null) return NotFound();

            return Ok(response);
        }
    }
}