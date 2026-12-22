using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;
using BookingApp.API.Services.HotelService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    /// <summary>
    /// Контроллер для управления отелями.
    /// </summary>
    [ApiController]
    [Route("api/hotel")]
    public class HotelController(IHotelService hotelService) : ControllerBase
    {
        private readonly IHotelService _hotelService = hotelService;

        /// <summary>
        /// Создаёт новый отель.
        /// </summary>
        /// <param name="hotelRequest">Данные нового отеля.</param>
        /// <returns>Созданный отель.</returns>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<HotelResponseDto>> CreateHotel([FromBody] CreateHotelRequestDto hotelRequest)
        {
            var response = await _hotelService.CreateHotelAsync(hotelRequest);

            return Ok(response);
        }

        /// <summary>
        /// Возвращает постраничный список отелей.
        /// </summary>
        /// <param name="page">Номер страницы (начиная с 1).</param>
        /// <param name="pageSize">Количество элементов на странице (максимум 100).</param>
        /// <param name="sortBy">Поле сортировки: title, rating.</param>
        /// <param name="descending">Сортировка по убыванию.</param>
        /// <response code="200">Постраничный список отелей.</response>
        [HttpGet]
        public async Task<ActionResult<PagedResult<HotelResponseDto>>> GetHotels(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool descending = false)
        {
            var response = await _hotelService.GetHotelsAsync(page, pageSize, sortBy, descending);
            return Ok(response);
        }

        /// <summary>
        /// Возвращает отель по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор отеля.</param>
        /// <returns>Отель или 404, если не найден.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<HotelResponseDto>> GetHotelById(int id)
        {
            var response = await _hotelService.GetHotelByIdAsync(id);

            if (response == null) return NotFound();

            return Ok(response);
        }

        /// <summary>
        /// Удаляет отель по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор отеля.</param>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteHotelByIdAsync(int id)
        {
            var response = await _hotelService.DeleteHotelByIdAsync(id);

            if (response) return NoContent();

            return NotFound();
        }

        /// <summary>
        /// Обновляет данные существующего отеля.
        /// </summary>
        /// <param name="id">Идентификатор отеля.</param>
        /// <param name="hotelRequest">Новые данные отеля.</param>
        /// <returns>Обновлённый отель или 404, если не найден.</returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<HotelResponseDto>> UpdateHotelAsync(int id, [FromBody] UpdateHotelRequestDto hotelRequest)
        {
            var response = await _hotelService.UpdateHotelAsync(id, hotelRequest);

            if (response == null) return NotFound();

            return Ok(response);
        }
    }
}