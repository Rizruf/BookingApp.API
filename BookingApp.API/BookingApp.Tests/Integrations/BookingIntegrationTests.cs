using System.Net;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Common;

namespace BookingApp.Tests.Integrations
{
    public class BookingIntegrationTests : IntegrationTestBase
    {
        [Fact]
        public async Task CreateBooking_WithoutToken_ReturnsUnauthorized()
        {
            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 1
            };

            var response = await Client.PostAsJsonAsync("/api/booking", dto, TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateBooking_WhenRoomDoesNotExist_ReturnsBadRequest()
        {
            var token = await GetAuthTokenAsync();
            var guest = await SeedGuestAsync(token);
            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = guest.Id,
                RoomId = 99999
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/booking", token, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateBooking_WhenGuestDoesNotExist_ReturnsBadRequest()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);

            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 99999,
                RoomId = room.Id
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/booking", token, dto);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateBooking_WhenDatesOverlap_ReturnsBadRequest()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);
            var guest1 = await SeedGuestAsync(token, "Bob");
            var guest2 = await SeedGuestAsync(token, "Rob");

            await SeedBookingAsync(token, room.Id, guest1.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));

            var overlapping = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 3),
                CheckOut = new DateOnly(2026, 12, 7),
                GuestId = guest2.Id,
                RoomId = room.Id
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/booking", token, overlapping);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var getResponse = await SendAuthorizedAsync(HttpMethod.Get, $"/api/booking?roomId={room.Id}", token);
            getResponse.EnsureSuccessStatusCode();
            var page = await getResponse.Content.ReadFromJsonAsync<PagedResult<BookingResponseDto>>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(page);
            Assert.Equal(1, page!.TotalCount);
        }

        [Fact]
        public async Task CreateBooking_WithValidData_ReturnsOkAndPersists()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);
            var guest = await SeedGuestAsync(token);

            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = guest.Id,
                RoomId = room.Id
            };

            var createResponse = await SendAuthorizedAsync(HttpMethod.Post, "/api/booking", token, dto);
            createResponse.EnsureSuccessStatusCode();

            var created = await createResponse.Content.ReadFromJsonAsync<BookingResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(created);
            Assert.True(created!.Id > 0);
            Assert.Equal(dto.CheckIn, created.CheckIn);
            Assert.Equal(dto.CheckOut, created.CheckOut);
            Assert.Equal(dto.GuestId, created.GuestId);
            Assert.Equal(dto.RoomId, created.RoomId);

            var getResponse = await SendAuthorizedAsync(HttpMethod.Get, $"/api/booking/{created.Id}", token);
            getResponse.EnsureSuccessStatusCode();
            var fetched = await getResponse.Content.ReadFromJsonAsync<BookingResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(fetched);
            Assert.Equal(created.Id, fetched!.Id);
        }

        [Fact]
        public async Task UpdateBooking_WhenDatesOverlapOtherBooking_ReturnsConflict()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);
            var guest1 = await SeedGuestAsync(token, "Bob");
            var guest2 = await SeedGuestAsync(token, "Rob");

            await SeedBookingAsync(token, room.Id, guest1.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));
            var booking2 = await SeedBookingAsync(token, room.Id, guest2.Id, new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15));

            var update = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 3),
                CheckOut = new DateOnly(2026, 12, 7),
                GuestId = guest2.Id,
                RoomId = room.Id
            };

            var response = await SendAuthorizedAsync(HttpMethod.Put, $"/api/booking/{booking2.Id}", token, update);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var errorJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("already booked", errorJson);

            var getResponse = await SendAuthorizedAsync(HttpMethod.Get, $"/api/booking/{booking2.Id}", token);
            getResponse.EnsureSuccessStatusCode();
            var fetched = await getResponse.Content.ReadFromJsonAsync<BookingResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(fetched);
            Assert.Equal(new DateOnly(2026, 12, 10), fetched!.CheckIn);
            Assert.Equal(new DateOnly(2026, 12, 15), fetched.CheckOut);
        }

        [Fact]
        public async Task UpdateBooking_WhenBookingDoesNotExist_ReturnsNotFound()
        {
            var token = await GetAuthTokenAsync();
            var update = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = 1,
                RoomId = 1
            };

            var response = await SendAuthorizedAsync(HttpMethod.Put, "/api/booking/99999", token, update);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateBooking_WhenRoomDoesNotExist_ReturnsConflict()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room = await SeedRoomAsync(token, hotel.Id);
            var guest = await SeedGuestAsync(token);
            var booking = await SeedBookingAsync(token, room.Id, guest.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));

            var update = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 15),
                GuestId = guest.Id,
                RoomId = 99999
            };

            var response = await SendAuthorizedAsync(HttpMethod.Put, $"/api/booking/{booking.Id}", token, update);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            var errorJson = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Room with this Id does not exist", errorJson);
        }

        [Fact]
        public async Task GetBookings_WithRoomIdFilter_ReturnsOnlyMatching()
        {
            var token = await GetAuthTokenAsync();
            var hotel = await SeedHotelAsync(token);
            var room1 = await SeedRoomAsync(token, hotel.Id);
            var room2 = await SeedRoomAsync(token, hotel.Id);
            var guest = await SeedGuestAsync(token);

            await SeedBookingAsync(token, room1.Id, guest.Id, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5));
            await SeedBookingAsync(token, room2.Id, guest.Id, new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15));

            var response = await SendAuthorizedAsync(HttpMethod.Get, $"/api/booking?roomId={room1.Id}", token);
            response.EnsureSuccessStatusCode();

            var page = await response.Content.ReadFromJsonAsync<PagedResult<BookingResponseDto>>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(page);
            Assert.Equal(1, page!.TotalCount);
            Assert.Single(page.Items);
            Assert.Equal(room1.Id, page.Items[0].RoomId);
        }
    }
}