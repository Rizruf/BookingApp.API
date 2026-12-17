using BookingApp.API.Controllers;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Guest;
using BookingApp.API.Services.GuestService;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingApp.Tests.Controllers
{
    public class GuestControllerTests
    {
        private readonly Mock<IGuestService> _mockGuestService = new();
        private readonly GuestController _sut;

        public GuestControllerTests()
        {
            _sut = new GuestController(_mockGuestService.Object);
        }

        [Fact]
        public async Task CreateGuest_WhenServiceReturnsDto_ReturnsOk()
        {
            var request = new CreateGuestRequestDto
            {
                Name = "Bob",
                Surname = "Beginski",
                PhoneNumber = "89993456789",
                Gender = Gender.Male
            };

            var expected = new GuestResponseDto
            {
                Id = 1,
                Name = request.Name,
                Surname = request.Surname,
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender
            };

            _mockGuestService
                .Setup(s => s.CreateGuestAsync(request))
                .ReturnsAsync(expected);

            var result = await _sut.CreateGuest(request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.Name, dto.Name);
            _mockGuestService.Verify(s => s.CreateGuestAsync(request), Times.Once);
        }

        [Fact]
        public async Task GetGuests_WhenServiceReturnsPage_ReturnsOkWithPage()
        {
            var page = new PagedResult<GuestResponseDto>(
                [
                    new() { Id = 1, Name = "Bob", Surname = "B", PhoneNumber = "8999", Gender = Gender.Male },
                    new() { Id = 2, Name = "Rob", Surname = "R", PhoneNumber = "8977", Gender = Gender.Male }
                ],
                Page: 1,
                PageSize: 20,
                TotalCount: 2);

            _mockGuestService
                .Setup(s => s.GetGuestsAsync(1, 20, "surname", true))
                .ReturnsAsync(page);

            var result = await _sut.GetGuests(page: 1, pageSize: 20, sortBy: "surname", descending: true);

            var actual = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(2, actual.TotalCount);
            Assert.Equal(2, actual.Items.Count);
            _mockGuestService.Verify(s => s.GetGuestsAsync(1, 20, "surname", true), Times.Once);
        }

        [Fact]
        public async Task GetGuestById_WhenGuestExists_ReturnsOk()
        {
            var expected = new GuestResponseDto
            {
                Id = 1,
                Name = "Bob",
                Surname = "Beginski",
                PhoneNumber = "89993456789",
                Gender = Gender.Male
            };

            _mockGuestService
                .Setup(s => s.GetGuestByIdAsync(1))
                .ReturnsAsync(expected);

            var result = await _sut.GetGuestById(1);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(expected.Name, dto.Name);
        }

        [Fact]
        public async Task GetGuestById_WhenGuestDoesNotExist_ReturnsNotFound()
        {
            _mockGuestService
                .Setup(s => s.GetGuestByIdAsync(99999))
                .ReturnsAsync((GuestResponseDto?)null);

            var result = await _sut.GetGuestById(99999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task UpdateGuestAsync_WhenGuestExists_ReturnsOk()
        {
            var request = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Male
            };

            var expected = new GuestResponseDto
            {
                Id = 1,
                Name = request.Name,
                Surname = request.Surname,
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender
            };

            _mockGuestService
                .Setup(s => s.UpdateGuestAsync(1, request))
                .ReturnsAsync(expected);

            var result = await _sut.UpdateGuestAsync(1, request);

            var dto = ControllerTestHelpers.AssertOkResult(result);
            Assert.Equal(expected.Id, dto.Id);
            Assert.Equal(request.Name, dto.Name);
        }

        [Fact]
        public async Task UpdateGuestAsync_WhenGuestDoesNotExist_ReturnsNotFound()
        {
            var request = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Male
            };

            _mockGuestService
                .Setup(s => s.UpdateGuestAsync(99999, request))
                .ReturnsAsync((GuestResponseDto?)null);

            var result = await _sut.UpdateGuestAsync(99999, request);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestExists_ReturnsNoContent()
        {
            _mockGuestService
                .Setup(s => s.DeleteGuestByIdAsync(1))
                .ReturnsAsync(true);

            var result = await _sut.DeleteGuestByIdAsync(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestDoesNotExist_ReturnsNotFound()
        {
            _mockGuestService
                .Setup(s => s.DeleteGuestByIdAsync(99999))
                .ReturnsAsync(false);

            var result = await _sut.DeleteGuestByIdAsync(99999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}