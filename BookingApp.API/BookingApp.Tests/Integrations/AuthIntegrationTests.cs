using System.Net;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Auth;

namespace BookingApp.Tests.Integrations
{
    public class AuthIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task RegisterAndLogin_WhenCredentialsAreValid_ReturnsToken()
        {
            var email = $"user_{Guid.NewGuid()}@test.com";
            const string password = "password123";

            var registerResponse = await Client.PostAsJsonAsync(
                "/api/auth/register",
                new RegisterRequestDto(email, password),
                TestContext.Current.CancellationToken);
            registerResponse.EnsureSuccessStatusCode();

            var loginResponse = await Client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequestDto(email, password),
                TestContext.Current.CancellationToken);
            loginResponse.EnsureSuccessStatusCode();

            var result = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(result);
            Assert.False(string.IsNullOrWhiteSpace(result!.Token));
        }

        [Fact]
        public async Task Register_WhenEmailAlreadyExists_ReturnsBadRequest()
        {
            var email = $"user_{Guid.NewGuid()}@test.com";
            const string password = "password123";

            var first = await Client.PostAsJsonAsync(
                "/api/auth/register",
                new RegisterRequestDto(email, password),
                TestContext.Current.CancellationToken);
            first.EnsureSuccessStatusCode();

            var second = await Client.PostAsJsonAsync(
                "/api/auth/register",
                new RegisterRequestDto(email, password),
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
            var content = await second.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("already exists", content);
        }

        [Fact]
        public async Task Register_WhenInvalidEmailAndShortPassword_ReturnsBadRequestWithValidationErrors()
        {
            var response = await Client.PostAsJsonAsync(
                "/api/auth/register",
                new RegisterRequestDto("not-an-email", "123"),
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var errors = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Email", errors);
            Assert.Contains("Password", errors);
        }

        [Fact]
        public async Task Login_WhenUserDoesNotExist_ReturnsUnauthorized()
        {
            var response = await Client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequestDto($"missing_{Guid.NewGuid()}@test.com", "password123"),
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_WhenPasswordIsInvalid_ReturnsUnauthorized()
        {
            var email = $"user_{Guid.NewGuid()}@test.com";
            await Client.PostAsJsonAsync(
                "/api/auth/register",
                new RegisterRequestDto(email, "password123"),
                TestContext.Current.CancellationToken);

            var response = await Client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequestDto(email, "wrong-password"),
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}