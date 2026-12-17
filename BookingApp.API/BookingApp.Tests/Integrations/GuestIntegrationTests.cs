using System.Net;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Guest;
using Domain.Enums;

namespace BookingApp.Tests.Integrations
{
    public class GuestIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task GetGuests_WithoutToken_ReturnsUnauthorized()
        {
            var response = await Client.GetAsync("/api/guest", TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateGuest_WithValidData_ReturnsOkAndPersists()
        {
            var token = await GetAuthTokenAsync();
            var dto = new CreateGuestRequestDto
            {
                Name = "Bob",
                Surname = "Beginski",
                PhoneNumber = "89993456789",
                Gender = Gender.Male
            };

            var createResponse = await SendAuthorizedAsync(HttpMethod.Post, "/api/guest", token, dto);
            createResponse.EnsureSuccessStatusCode();

            var created = await createResponse.Content.ReadFromJsonAsync<GuestResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(created);
            Assert.True(created!.Id > 0);
            Assert.Equal(dto.Name, created.Name);
            Assert.Equal(dto.Surname, created.Surname);
            Assert.Equal(dto.PhoneNumber, created.PhoneNumber);
            Assert.Equal(dto.Gender, created.Gender);

            var getByIdResponse = await SendAuthorizedAsync(HttpMethod.Get, $"/api/guest/{created.Id}", token);
            getByIdResponse.EnsureSuccessStatusCode();
            var fetched = await getByIdResponse.Content.ReadFromJsonAsync<GuestResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(fetched);
            Assert.Equal(created.Id, fetched!.Id);

            var getAllResponse = await SendAuthorizedAsync(HttpMethod.Get, "/api/guest", token);
            getAllResponse.EnsureSuccessStatusCode();
            var page = await getAllResponse.Content.ReadFromJsonAsync<PagedResult<GuestResponseDto>>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(page);
            Assert.Equal(1, page!.TotalCount);
        }

        [Fact]
        public async Task CreateGuest_WithInvalidDto_ReturnsBadRequestWithValidationErrors()
        {
            var token = await GetAuthTokenAsync();
            var invalid = new CreateGuestRequestDto
            {
                Name = "",
                Surname = "",
                PhoneNumber = "abc",
                Gender = (Gender)999
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/guest", token, invalid);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var errors = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Name", errors);
            Assert.Contains("Surname", errors);
            Assert.Contains("PhoneNumber", errors);
            Assert.Contains("Gender", errors);
        }

        [Fact]
        public async Task UpdateGuest_WhenGuestDoesNotExist_ReturnsNotFound()
        {
            var token = await GetAuthTokenAsync();
            var dto = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Male
            };

            var response = await SendAuthorizedAsync(HttpMethod.Put, "/api/guest/99999", token, dto);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteGuest_WhenExists_ReturnsNoContent()
        {
            var token = await GetAuthTokenAsync();
            var guest = await SeedGuestAsync(token);

            var deleteResponse = await SendAuthorizedAsync(HttpMethod.Delete, $"/api/guest/{guest.Id}", token);
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var getResponse = await SendAuthorizedAsync(HttpMethod.Get, $"/api/guest/{guest.Id}", token);
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }
    }
}