using System.Net;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Common;
using BookingApp.API.DTOs.Room;

namespace BookingApp.Tests.Integrations
{
    public class RoomIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task CreateRoom_WithoutToken_ReturnsUnauthorized()
        {
            var dto = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 1
            };

            var response = await Client.PostAsJsonAsync("/api/room", dto, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateRoom_WhenHotelDoesNotExist_ReturnsBadRequest()
        {
            var token = await GetAdminTokenAsync();
            var dto = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 99999
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/room", token, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("does not exist", content);
        }

        [Fact]
        public async Task CreateRoom_WithInvalidDto_ReturnsBadRequestWithValidationErrors()
        {
            var token = await GetAdminTokenAsync();
            var invalid = new CreateRoomRequestDto
            {
                Type = "",
                Price = 0,
                Description = "test",
                SleepingPlaces = 0,
                HotelId = 0
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/room", token, invalid);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var errors = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Type", errors);
            Assert.Contains("Price", errors);
            Assert.Contains("SleepingPlaces", errors);
            Assert.Contains("HotelId", errors);
        }

        [Fact]
        public async Task CreateRoom_WithValidData_ReturnsOkAndPersists()
        {
            var token = await GetAdminTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var dto = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = hotel.Id
            };

            var createResponse = await SendAuthorizedAsync(HttpMethod.Post, "/api/room", token, dto);
            createResponse.EnsureSuccessStatusCode();

            var created = await createResponse.Content.ReadFromJsonAsync<RoomResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(created);
            Assert.True(created!.Id > 0);
            Assert.Equal(hotel.Id, created.HotelId);
            Assert.Equal("Double", created.Type);

            var getByIdResponse = await Client.GetAsync($"/api/room/{created.Id}", TestContext.Current.CancellationToken);
            getByIdResponse.EnsureSuccessStatusCode();
            var fetched = await getByIdResponse.Content.ReadFromJsonAsync<RoomResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(fetched);
            Assert.Equal(created.Id, fetched!.Id);

            var getAllResponse = await Client.GetAsync($"/api/room?hotelId={hotel.Id}", TestContext.Current.CancellationToken);
            getAllResponse.EnsureSuccessStatusCode();
            var page = await getAllResponse.Content.ReadFromJsonAsync<PagedResult<RoomResponseDto>>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(page);
            Assert.Equal(1, page!.TotalCount);
            Assert.Contains(page.Items, r => r.Id == created.Id);
        }

        [Fact]
        public async Task UpdateRoom_WhenHotelDoesNotExist_ReturnsNotFound()
        {
            var token = await GetAdminTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);

            var updateDto = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 99999
            };

            var response = await SendAuthorizedAsync(HttpMethod.Put, $"/api/room/{room.Id}", token, updateDto);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}