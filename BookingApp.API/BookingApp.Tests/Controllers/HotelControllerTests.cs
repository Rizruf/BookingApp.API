using BookingApp.API.Controllers;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;
using BookingApp.API.Services.HotelService;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingApp.Tests.Controllers
{
    public class HotelControllerTests
    {
        private readonly Mock<IHotelService> _mockHotelService = new();
        private readonly HotelController _sut;

        public HotelControllerTests()
        {
            _sut = new HotelController(_mockHotelService.Object);
        }

        [Fact]
        public async Task CreateHotel_WhenServiceReturnsDto_ReturnsOk()
        {
            var request = new CreateHotelRequestDto
            {
                Title = "BananaHotel",
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            var expected = new HotelResponseDto
            {
                Id = 1,
                Title = "BananaHotel",
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            _mockHotelService
                .Setup(s => s.CreateHotelAsync(It.IsAny<CreateHotelRequestDto>()))
                .ReturnsAsync(expected);

            var result = await _sut.CreateHotel(request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(expected.Title, dto.Title);
            _mockHotelService.Verify(s => s.CreateHotelAsync(request), Times.Once);
        }

        [Fact]
        public async Task GetHotels_WhenServiceReturnsPage_ReturnsOkWithPage()
        {
            var page = new PagedResult<HotelResponseDto>(
                [
                    new() { Id = 1, Title = "H1", Address = "A1", Description = "D1", Rating = 8.0 },
                    new() { Id = 2, Title = "H2", Address = "A2", Description = "D2", Rating = 9.0 }
                ],
                Page: 2,
                PageSize: 10,
                TotalCount: 25);

            _mockHotelService
                .Setup(s => s.GetHotelsAsync(2, 10, "title", true))
                .ReturnsAsync(page);

            var result = await _sut.GetHotels(page: 2, pageSize: 10, sortBy: "title", descending: true);

            var actual = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(2, actual.Page);
            Assert.Equal(10, actual.PageSize);
            Assert.Equal(25, actual.TotalCount);
            Assert.Equal(2, actual.Items.Count);
            _mockHotelService.Verify(s => s.GetHotelsAsync(2, 10, "title", true), Times.Once);
        }

        [Fact]
        public async Task GetHotelById_WhenHotelExists_ReturnsOk()
        {
            var expected = new HotelResponseDto
            {
                Id = 1,
                Title = "BananaHotel",
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            _mockHotelService
                .Setup(s => s.GetHotelByIdAsync(1))
                .ReturnsAsync(expected);

            var result = await _sut.GetHotelById(1);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(expected.Title, dto.Title);
        }

        [Fact]
        public async Task GetHotelById_WhenHotelDoesNotExist_ReturnsNotFound()
        {
            _mockHotelService
                .Setup(s => s.GetHotelByIdAsync(99999))
                .ReturnsAsync((HotelResponseDto?)null);

            var result = await _sut.GetHotelById(99999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateHotelAsync_WhenHotelExists_ReturnsOk()
        {
            var request = new UpdateHotelRequestDto
            {
                Title = "AnanasHotel",
                Address = "bivola 77a",
                Description = "Green Hotel",
                Rating = 8.3
            };

            var expected = new HotelResponseDto
            {
                Id = 1,
                Title = request.Title,
                Address = request.Address,
                Description = request.Description,
                Rating = request.Rating
            };

            _mockHotelService
                .Setup(s => s.UpdateHotelAsync(1, request))
                .ReturnsAsync(expected);

            var result = await _sut.UpdateHotelAsync(1, request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.Title, dto.Title);
            Assert.Equal(request.Rating, dto.Rating);
        }

        [Fact]
        public async Task UpdateHotelAsync_WhenHotelDoesNotExist_ReturnsNotFound()
        {
            var request = new UpdateHotelRequestDto
            {
                Title = "AnanasHotel",
                Address = "bivola 77a",
                Description = "Green Hotel",
                Rating = 8.3
            };

            _mockHotelService
                .Setup(s => s.UpdateHotelAsync(99999, request))
                .ReturnsAsync((HotelResponseDto?)null);

            var result = await _sut.UpdateHotelAsync(99999, request);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteHotelByIdAsync_WhenHotelExists_ReturnsNoContent()
        {
            _mockHotelService
                .Setup(s => s.DeleteHotelByIdAsync(1))
                .ReturnsAsync(true);

            var result = await _sut.DeleteHotelByIdAsync(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteHotelByIdAsync_WhenHotelDoesNotExist_ReturnsNotFound()
        {
            _mockHotelService
                .Setup(s => s.DeleteHotelByIdAsync(99999))
                .ReturnsAsync(false);

            var result = await _sut.DeleteHotelByIdAsync(99999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}