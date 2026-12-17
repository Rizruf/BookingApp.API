using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Room;
using BookingApp.API.Services.RoomService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    /// <summary>
    /// Контроллер для управления комнатами (номерами) отелей.
    /// </summary>
    [ApiController]
    [Route("api/room")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        /// Создаёт новую комнату в отеле.
        /// </summary>
        /// <param name="roomRequest">Данные новой комнаты.</param>
        /// <returns>Созданная комната.</returns>
        /// <response code="200">Комната успешно создана.</response>
        /// <response code="400">Отель с указанным HotelId не существует.</response>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RoomResponseDto>> CreateRoom([FromBody] CreateRoomRequestDto roomRequest)
        {
            var response = await _roomService.CreateRoomAsync(roomRequest);

            if (response == null) return BadRequest("Hotel with this Id does not exist.");

            return Ok(response);
        }

        /// <summary>
        /// Возвращает список всех комнат.
        /// </summary>
        /// <returns>Список комнат.</returns>
        [HttpGet]
        public async Task<ActionResult<PagedResult<RoomResponseDto>>> GetRooms
         ([FromQuery] int page = 1,
          [FromQuery] int pageSize = 20,
          [FromQuery] string? sortBy = null,
          [FromQuery] bool descending = false,
          [FromQuery] int? hotelId = null)

        {
            var response = await _roomService.GetRoomsAsync(page, pageSize, sortBy, descending, hotelId);
            return Ok(response);
        }

        /// <summary>
        /// Возвращает комнату по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор комнаты.</param>
        /// <returns>Комната или 404, если не найдена.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomResponseDto?>> GetRoomById(int id)
        {
            var response = await _roomService.GetRoomByIdAsync(id);

            if (response == null) return NotFound();

            return response;
        }

        /// <summary>
        /// Удаляет комнату по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор комнаты.</param>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRoomByIdAsync(int id)
        {
            var response = await _roomService.DeleteRoomByIdAsync(id);

            if (response) return NoContent();

            return NotFound();
        }

        /// <summary>
        /// Обновляет данные существующей комнаты.
        /// </summary>
        /// <param name="id">Идентификатор комнаты.</param>
        /// <param name="roomRequest">Новые данные комнаты.</param>
        /// <returns>Обновлённая комната.</returns>
        /// <response code="200">Комната успешно обновлена.</response>
        /// <response code="404">Комната или указанный отель не найдены.</response>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<RoomResponseDto>> UpdateRoomAsync(int id, [FromBody] UpdateRoomRequestDto roomRequest)
        {
            var response = await _roomService.UpdateRoomAsync(id, roomRequest);

            if (response == null) return NotFound();

            return Ok(response);
        }
    }
}