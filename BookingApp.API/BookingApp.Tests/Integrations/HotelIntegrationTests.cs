using System.Net;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Auth;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Hotel;

namespace BookingApp.Tests.Integrations
{
    public class HotelIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task GetHotels_WhenEmpty_ReturnsOkWithEmptyItems()
        {
            var response = await Client.GetAsync("/api/hotel", TestContext.Current.CancellationToken);

            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<PagedResult<HotelResponseDto>>(
                cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Empty(result!.Items);
            Assert.Equal(0, result.TotalCount);
        }

        [Fact]
        public async Task GetHotelById_WhenNotFound_ReturnsNotFound()
        {
            var response = await Client.GetAsync("/api/hotel/99999", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteHotel_WithoutToken_ReturnsUnauthorized()
        {
            var response = await Client.DeleteAsync("/api/hotel/1", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateHotel_WithRegularUserToken_ReturnsForbidden()
        {
            var userToken = await GetAuthTokenAsync();

            var dto = new CreateHotelRequestDto
            {
                Title = "BananaHotel",
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/hotel", userToken, dto);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateHotel_WithInvalidDto_ReturnsBadRequestWithValidationErrors()
        {
            var adminToken = await GetAdminTokenAsync();

            var invalidDto = new CreateHotelRequestDto
            {
                Title = "",
                Address = "",
                Description = "test",
                Rating = 99
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/hotel", adminToken, invalidDto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var errors = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Title", errors);
            Assert.Contains("Address", errors);
            Assert.Contains("Rating", errors);
        }
    }
}