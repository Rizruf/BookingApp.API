using BookingApp.API.Controllers;
using BookingApp.API.DTOs.Auth;
using BookingApp.API.Services.AuthService;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace BookingApp.Tests.Controllers
{
    public class AuthControllerTests
    {

        [Fact]
        public async Task Register_WhenServiceReturnsTrue_ReturnsOk()
        {

            var mockAuthServ = new Mock<IAuthService>();

            mockAuthServ.Setup(s => s.RegisterAsync(It.IsAny<RegisterRequestDto>())).ReturnsAsync(true);

            var sut = new AuthController(mockAuthServ.Object);

            var request = new RegisterRequestDto("test@test.com", "password123");

            var result = await sut.Register(request);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Register_WhenServiceReturnsFalse_ReturnsBadRequest()
        {
            var mockAuthServ = new Mock<IAuthService>();

            mockAuthServ.Setup(s => s.RegisterAsync(It.IsAny<RegisterRequestDto>())).ReturnsAsync(false);

            var sut = new AuthController(mockAuthServ.Object);

            var request = new RegisterRequestDto("test@test.com", "password123");

            var result = await sut.Register(request);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Login_WhenServiceReturnsToken_ReturnsOkWithToken()
        {
            var mockAuthServ = new Mock<IAuthService>();

            mockAuthServ.Setup(s => s.LoginAsync(It.IsAny<LoginRequestDto>()))
            .ReturnsAsync(new LoginResponseDto("fake_token", "fake_refresh"));

            var sut = new AuthController(mockAuthServ.Object);
            var request = new LoginRequestDto("test@test.com", "password123");
            var result = await sut.Login(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var dto = Assert.IsType<LoginResponseDto>(okResult.Value);
            Assert.Equal("fake_token", dto.Token);
            Assert.Equal("fake_refresh", dto.RefreshToken);
        }

        [Fact]
        public async Task Login_WhenServiceReturnsNull_ReturnsUnauthorized()
        {
            var mockAuthServ = new Mock<IAuthService>();

            mockAuthServ.Setup(s => s.LoginAsync(It.IsAny<LoginRequestDto>()))
            .ReturnsAsync((LoginResponseDto?)null);

            var sut = new AuthController(mockAuthServ.Object);

            var request = new LoginRequestDto("test@test.com", "password123");

            var result = await sut.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

    }
}
