using BookingApp.API.Controllers;
using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Common;
using BookingApp.API.Services.BookingService;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingApp.Tests.Controllers
{
    public class BookingControllerTests
    {
        private readonly Mock<IBookingService> _mockBookingService = new();
        private readonly BookingController _sut;

        public BookingControllerTests()
        {
            _sut = new BookingController(_mockBookingService.Object);
        }

        [Fact]
        public async Task CreateBooking_WhenServiceReturnsDto_ReturnsOk()
        {
            var request = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 1
            };

            var expected = new BookingResponseDto
            {
                Id = 1,
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                GuestId = request.GuestId,
                RoomId = request.RoomId
            };

            _mockBookingService
                .Setup(s => s.CreateBookingAsync(request))
                .ReturnsAsync(expected);

            var result = await _sut.CreateBooking(request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.CheckIn, dto.CheckIn);
            _mockBookingService.Verify(s => s.CreateBookingAsync(request), Times.Once);
        }

        [Fact]
        public async Task CreateBooking_WhenServiceReturnsNull_ReturnsBadRequest()
        {
            var request = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 1
            };

            _mockBookingService
                .Setup(s => s.CreateBookingAsync(request))
                .ReturnsAsync((BookingResponseDto?)null);

            var result = await _sut.CreateBooking(request);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetBooking_WhenServiceReturnsPage_ReturnsOkWithPage()
        {
            var page = new PagedResult<BookingResponseDto>(
                [
                    new() { Id = 1, CheckIn = new DateOnly(2026, 12, 1), CheckOut = new DateOnly(2026, 12, 5), GuestId = 1, RoomId = 1 },
                    new() { Id = 2, CheckIn = new DateOnly(2026, 12, 10), CheckOut = new DateOnly(2026, 12, 15), GuestId = 2, RoomId = 2 }
                ],
                Page: 2,
                PageSize: 10,
                TotalCount: 25);

            _mockBookingService
                .Setup(s => s.GetBookingsAsync(2, 10, "checkin", true, 1, null))
                .ReturnsAsync(page);

            var result = await _sut.GetBooking(page: 2, pageSize: 10, sortBy: "checkin", descending: true, roomId: 1, guestId: null);

            var actual = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(2, actual.Page);
            Assert.Equal(25, actual.TotalCount);
            Assert.Equal(2, actual.Items.Count);
            _mockBookingService.Verify(s => s.GetBookingsAsync(2, 10, "checkin", true, 1, null), Times.Once);
        }

        [Fact]
        public async Task GetBookingByIdAsync_WhenBookingExists_ReturnsOk()
        {
            var expected = new BookingResponseDto
            {
                Id = 1,
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 1
            };

            _mockBookingService
                .Setup(s => s.GetBookingByIdAsync(1))
                .ReturnsAsync(expected);

            var result = await _sut.GetBookingByIdAsync(1);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(expected.CheckIn, dto.CheckIn);
        }

        [Fact]
        public async Task GetBookingByIdAsync_WhenBookingDoesNotExist_ReturnsNotFound()
        {
            _mockBookingService
                .Setup(s => s.GetBookingByIdAsync(99999))
                .ReturnsAsync((BookingResponseDto?)null);

            var result = await _sut.GetBookingByIdAsync(99999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenBookingExists_ReturnsOk()
        {
            var request = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = 2,
                RoomId = 2
            };

            var expected = new BookingResponseDto
            {
                Id = 1,
                CheckIn = request.CheckIn,
                CheckOut = request.CheckOut,
                GuestId = request.GuestId,
                RoomId = request.RoomId
            };

            _mockBookingService
                .Setup(s => s.UpdateBookingAsync(1, request))
                .ReturnsAsync(expected);

            var result = await _sut.UpdateBookingAsync(1, request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.CheckOut, dto.CheckOut);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenBookingDoesNotExist_ReturnsNotFound()
        {
            var request = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = 2,
                RoomId = 2
            };

            _mockBookingService
                .Setup(s => s.UpdateBookingAsync(99999, request))
                .ReturnsAsync((BookingResponseDto?)null);

            var result = await _sut.UpdateBookingAsync(99999, request);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteBookingByIdAsync_WhenBookingExists_ReturnsNoContent()
        {
            _mockBookingService
                .Setup(s => s.DeleteBookingByIdAsync(1))
                .ReturnsAsync(true);

            var result = await _sut.DeleteBookingByIdAsync(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteBookingByIdAsync_WhenBookingDoesNotExist_ReturnsNotFound()
        {
            _mockBookingService
                .Setup(s => s.DeleteBookingByIdAsync(99999))
                .ReturnsAsync(false);

            var result = await _sut.DeleteBookingByIdAsync(99999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}