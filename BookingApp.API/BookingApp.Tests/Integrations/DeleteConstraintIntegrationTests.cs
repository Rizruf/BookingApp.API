using System.Net;

namespace BookingApp.Tests.Integrations
{
    public class DeleteConstraintIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task DeleteHotel_WhenHasRooms_ReturnsConflict()
        {
            var adminToken = await GetAdminTokenAsync();
            var hotel = await SeedHotelAsync(adminToken);
            await SeedRoomAsync(adminToken, hotel.Id);

            var response = await SendAuthorizedAsync(HttpMethod.Delete, $"/api/hotel/{hotel.Id}", adminToken);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("existing rooms", content);
        }

        [Fact]
        public async Task DeleteRoom_WhenHasBookings_ReturnsConflict()
        {
            var adminToken = await GetAdminTokenAsync();
            var hotel = await SeedHotelAsync(adminToken);
            var room = await SeedRoomAsync(adminToken, hotel.Id);
            var guest = await SeedGuestAsync(await GetAuthTokenAsync());
            await SeedBookingAsync(await GetAuthTokenAsync(), room.Id, guest.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));

            var response = await SendAuthorizedAsync(HttpMethod.Delete, $"/api/room/{room.Id}", adminToken);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("existing bookings", content);
        }

        [Fact]
        public async Task DeleteGuest_WhenHasBookings_ReturnsConflict()
        {
            var adminToken = await GetAdminTokenAsync();
            var userToken = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(adminToken);
            var room = await SeedRoomAsync(adminToken, hotel.Id);
            var guest = await SeedGuestAsync(userToken);
            await SeedBookingAsync(userToken, room.Id, guest.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));

            var response = await SendAuthorizedAsync(HttpMethod.Delete, $"/api/guest/{guest.Id}", userToken);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("existing bookings", content);
        }
    }
}