using BookingApp.API.DTOs.Auth;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;
using System.Net;
using System.Net.Http.Headers;

namespace BookingApp.Tests.Integrations
{
    public class HotelIntegrationTests : IDisposable
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;

        public HotelIntegrationTests()
        {
            _factory = new CustomWebApplicationFactory();
            _client = _factory.CreateClient();
        }

        public void Dispose()
        {
            _client.Dispose();
            _factory.Dispose();
            GC.SuppressFinalize(this);
        }

        [Fact]
        public async Task GetHotels_WhenEmpty_ReturnsOkWithEmptyItems()
        {
            var response = await _client.GetAsync("/api/hotel", TestContext.Current.CancellationToken);

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<PagedResult<HotelResponseDto>>(cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Empty(result!.Items);
            Assert.Equal(0, result.TotalCount);
        }

        [Fact]
        public async Task GetHotelById_WhenNotFound_ReturnsNotFound()
        {
            var response = await _client.GetAsync("/api/hotel/99999", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteHotel_WithoutToken_ReturnsUnauthorized()
        {
            var response = await _client.DeleteAsync("/api/hotel/1", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task RegisterAndLogin_ReturnsToken()
        {
            var email = $"user_{Guid.NewGuid()}@test.com";
            var registerDto = new RegisterRequestDto(email, "password123");

            var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerDto, cancellationToken: TestContext.Current.CancellationToken);
            registerResponse.EnsureSuccessStatusCode();

            var loginDto = new LoginRequestDto(email, "password123");
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto, cancellationToken: TestContext.Current.CancellationToken);
            loginResponse.EnsureSuccessStatusCode();

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(loginResult);
            Assert.False(string.IsNullOrWhiteSpace(loginResult!.Token));
        }

        [Fact]
        public async Task CreateHotel_WithInvalidDto_ReturnsBadRequestWithValidationErrors()
        {
            var email = $"user_{Guid.NewGuid()}@test.com";
            await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto(email, "password123"), cancellationToken: TestContext.Current.CancellationToken);
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto(email, "password123"), cancellationToken: TestContext.Current.CancellationToken);
            var token = (await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: TestContext.Current.CancellationToken))!.Token;

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var invalidDto = new CreateHotelRequestDto
            {
                Title = "",
                Address = "",
                Description = "test",
                Rating = 99
            };

            var response = await _client.PostAsJsonAsync("/api/hotel", invalidDto, cancellationToken: TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var errors = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Title", errors);
            Assert.Contains("Address", errors);
            Assert.Contains("Rating", errors);
        }
    }
}