using BookingApp.API.DTOs.Rooms;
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
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<RoomResponseDto?>> CreateRoom([FromBody] CreateRoomRequestDto roomRequest)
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
        public async Task<ActionResult<List<RoomResponseDto>>> GetRooms()
        {
            var response = await _roomService.GetRoomsAsync();
            return response;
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
        /// <returns>Обновлённая комната или 404, если не найдена.</returns>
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