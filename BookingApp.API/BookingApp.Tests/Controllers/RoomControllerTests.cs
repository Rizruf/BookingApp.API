using BookingApp.API.Controllers;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Room;
using BookingApp.API.Services.RoomService;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingApp.Tests.Controllers
{
    public class RoomControllerTests
    {
        private readonly Mock<IRoomService> _mockRoomService = new();
        private readonly RoomController _sut;

        public RoomControllerTests()
        {
            _sut = new RoomController(_mockRoomService.Object);
        }

        [Fact]
        public async Task CreateRoom_WhenServiceReturnsDto_ReturnsOk()
        {
            var request = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 1
            };

            var expected = new RoomResponseDto
            {
                Id = 1,
                Type = request.Type,
                Price = request.Price,
                Description = request.Description,
                SleepingPlaces = request.SleepingPlaces,
                HotelId = request.HotelId
            };

            _mockRoomService
                .Setup(s => s.CreateRoomAsync(request))
                .ReturnsAsync(expected);

            var result = await _sut.CreateRoom(request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.Type, dto.Type);
            _mockRoomService.Verify(s => s.CreateRoomAsync(request), Times.Once);
        }

        [Fact]
        public async Task CreateRoom_WhenHotelDoesNotExist_ReturnsBadRequest()
        {
            var request = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 99999
            };

            _mockRoomService
                .Setup(s => s.CreateRoomAsync(request))
                .ReturnsAsync((RoomResponseDto?)null);

            var result = await _sut.CreateRoom(request);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetRooms_WhenServiceReturnsPage_ReturnsOkWithPage()
        {
            var page = new PagedResult<RoomResponseDto>(
                [
                    new() { Id = 1, Type = "Single", Price = 100, Description = "R1", SleepingPlaces = 1, HotelId = 1 },
                    new() { Id = 2, Type = "Double", Price = 200, Description = "R2", SleepingPlaces = 2, HotelId = 1 }
                ],
                Page: 1,
                PageSize: 10,
                TotalCount: 2);

            _mockRoomService
                .Setup(s => s.GetRoomsAsync(1, 10, "price", false, 1))
                .ReturnsAsync(page);

            var result = await _sut.GetRooms(page: 1, pageSize: 10, sortBy: "price", descending: false, hotelId: 1);

            var actual = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(2, actual.TotalCount);
            Assert.Equal(2, actual.Items.Count);
            Assert.All(actual.Items, r => Assert.Equal(1, r.HotelId));
        }

        [Fact]
        public async Task GetRoomById_WhenRoomExists_ReturnsOk()
        {
            var expected = new RoomResponseDto
            {
                Id = 1,
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 1
            };

            _mockRoomService
                .Setup(s => s.GetRoomByIdAsync(1))
                .ReturnsAsync(expected);

            var result = await _sut.GetRoomById(1);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(expected.Type, dto.Type);
        }

        [Fact]
        public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
        {
            _mockRoomService
                .Setup(s => s.GetRoomByIdAsync(99999))
                .ReturnsAsync((RoomResponseDto?)null);

            var result = await _sut.GetRoomById(99999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateRoomAsync_WhenRoomExists_ReturnsOk()
        {
            var request = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 2
            };

            var expected = new RoomResponseDto
            {
                Id = 1,
                Type = request.Type,
                Price = request.Price,
                Description = request.Description,
                SleepingPlaces = request.SleepingPlaces,
                HotelId = request.HotelId
            };

            _mockRoomService
                .Setup(s => s.UpdateRoomAsync(1, request))
                .ReturnsAsync(expected);

            var result = await _sut.UpdateRoomAsync(1, request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.Type, dto.Type);
            Assert.Equal(request.Price, dto.Price);
        }

        [Fact]
        public async Task UpdateRoomAsync_WhenRoomOrHotelDoesNotExist_ReturnsNotFound()
        {
            var request = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 99999
            };

            _mockRoomService
                .Setup(s => s.UpdateRoomAsync(1, request))
                .ReturnsAsync((RoomResponseDto?)null);

            var result = await _sut.UpdateRoomAsync(1, request);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteRoomByIdAsync_WhenRoomExists_ReturnsNoContent()
        {
            _mockRoomService
                .Setup(s => s.DeleteRoomByIdAsync(1))
                .ReturnsAsync(true);

            var result = await _sut.DeleteRoomByIdAsync(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteRoomByIdAsync_WhenRoomDoesNotExist_ReturnsNotFound()
        {
            _mockRoomService
                .Setup(s => s.DeleteRoomByIdAsync(99999))
                .ReturnsAsync(false);

            var result = await _sut.DeleteRoomByIdAsync(99999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}