using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Guest;
using BookingApp.API.Services.GuestService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    /// <summary>
    /// Контроллер для управления гостями.
    /// </summary>
    [ApiController]
    [Route("api/guest")]
    [Authorize]
    public class GuestController : ControllerBase
    {
        private readonly IGuestService _guestService;

        public GuestController(IGuestService guestService)
        {
            _guestService = guestService;
        }

        /// <summary>
        /// Создаёт нового гостя.
        /// </summary>
        /// <param name="guestRequest">Данные нового гостя.</param>
        /// <returns>Созданный гость.</returns>
        [HttpPost]
        public async Task<ActionResult<GuestResponseDto>> CreateGuest([FromBody] CreateGuestRequestDto guestRequest)
        {
            var response = await _guestService.CreateGuestAsync(guestRequest);

            return Ok(response);
        }

        /// <summary>
        /// Возвращает список всех гостей.
        /// </summary>
        /// <returns>Список гостей.</returns>
        [HttpGet]
        public async Task<ActionResult<PagedResult<GuestResponseDto>>> GetGuests
         ([FromQuery] int page = 1,
          [FromQuery] int pageSize = 20,
          [FromQuery] string? sortBy = null,
          [FromQuery] bool descending = false)

        {
            var response = await _guestService.GetGuestsAsync(page, pageSize, sortBy, descending);
            return Ok(response);
        }

        /// <summary>
        /// Возвращает гостя по его идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор гостя.</param>
        /// <returns>Гость или 404, если не найден.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<GuestResponseDto?>> GetGuestById(int id)
        {
            var response = await _guestService.GetGuestByIdAsync(id);

            if (response == null) return NotFound();

            return response;
        }

        /// <summary>
        /// Удаляет гостя по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор гостя.</param>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGuestByIdAsync(int id)
        {
            var response = await _guestService.DeleteGuestByIdAsync(id);

            if (response) return NoContent();

            return NotFound();
        }

        /// <summary>
        /// Обновляет данные существующего гостя.
        /// </summary>
        /// <param name="id">Идентификатор гостя.</param>
        /// <param name="guestRequest">Новые данные гостя.</param>
        /// <returns>Обновлённый гость или 404, если не найден.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<GuestResponseDto>> UpdateGuestAsync(int id, [FromBody] UpdateGuestRequestDto guestRequest)
        {
            var response = await _guestService.UpdateGuestAsync(id, guestRequest);

            if (response == null) return NotFound();
            
            return Ok(response);
        }
    }
}