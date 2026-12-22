using BookingApp.API.DTOs.Auth;
using BookingApp.API.Services.AuthService;
using Domain.Entities;
using Infrastructure;
using Infrastructure.Authentication;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BookingApp.Tests.Services
{
    public class AuthServiceTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                          .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task RegisterAsync_WhenEmailIsNew_ReturnsTrueAndSavesUser()
        {
            using var context = CreateDbContext();

            var request = new RegisterRequestDto("test@test.com", "password123");

            var mockHasher = new Mock<IPasswordHasher>();
            var mockJwt = new Mock<IJwtProvider>();

            mockHasher.Setup(x => x.Generate(It.IsAny<string>())).Returns("hashed_password");

            var sut = new AuthService(context, mockHasher.Object, mockJwt.Object);

            var result = await sut.RegisterAsync(request);

            Assert.True(result);

            var userInDb = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(userInDb);
            Assert.Equal("hashed_password", userInDb.PasswordHash);
        }

        [Fact]
        public async Task RegisterAsync_WhenEmailExists_ReturnsFalse()
        {
            using var context = CreateDbContext();

            var existingUser = new User("some_hash", "test@test.com", "User");

            await context.Users.AddAsync(existingUser, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request = new RegisterRequestDto("test@test.com", "Password123");

            var mockHasher = new Mock<IPasswordHasher>();
            var mockJwt = new Mock<IJwtProvider>();

            var sut = new AuthService(context, mockHasher.Object, mockJwt.Object);

            var result = await sut.RegisterAsync(request);

            Assert.False(result);

            var userCount = await context.Users.CountAsync(cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal(1, userCount);

            mockHasher.Verify(m => m.Generate(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenCredentialsAreValid_ReturnsToken()
        {
            using var context = CreateDbContext();

            var user = new User("hashedPassword", "test@test.com", "User");

            await context.Users.AddAsync(user, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var mockHasher = new Mock<IPasswordHasher>();
            var mockJwt = new Mock<IJwtProvider>();

            mockHasher.Setup(m => m.Verify("Password123", user.PasswordHash)).Returns(true);
            mockJwt.Setup(m => m.GenerateToken(It.IsAny<User>())).Returns("fake_token");
            mockJwt.Setup(m => m.GenerateRefreshToken()).Returns("fake_refresh");

            var sut = new AuthService(context, mockHasher.Object, mockJwt.Object);
            var loginRequest = new LoginRequestDto("test@test.com", "Password123");
            var result = await sut.LoginAsync(loginRequest);

            Assert.NotNull(result);
            Assert.Equal("fake_token", result!.Token);
            Assert.Equal("fake_refresh", result.RefreshToken);
        }

        [Fact]
        public async Task LoginAsync_WhenUserDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();

            var mockHasher = new Mock<IPasswordHasher>();
            var mockJwt = new Mock<IJwtProvider>();

            var sut = new AuthService(context, mockHasher.Object, mockJwt.Object);

            var loginRequest = new LoginRequestDto("test@test.com", "Password123");

            var result = await sut.LoginAsync(loginRequest);

            Assert.Null(result);

            mockHasher.Verify(m => m.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_WhenPasswordIsInvalid_ReturnsNull()
        {
            using var context = CreateDbContext();

            var user = new User("hashedPassword", "test@test.com", "User");

            await context.Users.AddAsync(user, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var mockHasher = new Mock<IPasswordHasher>();
            var mockJwt = new Mock<IJwtProvider>();

            mockHasher.Setup(m => m.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var sut = new AuthService(context, mockHasher.Object, mockJwt.Object);

            var loginRequest = new LoginRequestDto("test@test.com", "Password123");

            var result = await sut.LoginAsync(loginRequest);

            Assert.Null(result);

            mockJwt.Verify(m => m.GenerateToken(It.IsAny<User>()), Times.Never);
        }
    }
}
