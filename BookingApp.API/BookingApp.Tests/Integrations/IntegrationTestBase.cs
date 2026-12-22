using System.Net.Http.Headers;
using System.Net.Http.Json;
using BookingApp.API.DTOs.Auth;
using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Guest;
using BookingApp.API.DTOs.Hotel;
using BookingApp.API.DTOs.Room;
using Domain.Enums;

namespace BookingApp.Tests.Integrations
{
    public abstract class IntegrationTestBase : IDisposable
    {
        protected readonly CustomWebApplicationFactory Factory;
        protected readonly HttpClient Client;

        protected IntegrationTestBase()
        {
            Factory = new CustomWebApplicationFactory();
            Client = Factory.CreateClient();
        }

        public void Dispose()
        {
            Client.Dispose();
            Factory.Dispose();
            GC.SuppressFinalize(this);
        }

        protected async Task<string> GetAuthTokenAsync()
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

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(loginResult);
            return loginResult!.Token;
        }

        protected async Task<string> GetAdminTokenAsync()
        {
            var loginResponse = await Client.PostAsJsonAsync("/api/auth/login",
                new LoginRequestDto("admin@bookingapp.local", "Admin123!"),
                TestContext.Current.CancellationToken);
            loginResponse.EnsureSuccessStatusCode();

            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(loginResult);
            return loginResult!.Token;
        }

        protected async Task<HttpResponseMessage> SendAuthorizedAsync(
            HttpMethod method,
            string url,
            string token,
            object? body = null)
        {
            using var request = new HttpRequestMessage(method, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            if (body != null)
            {
                request.Content = JsonContent.Create(body);
            }

            return await Client.SendAsync(request, TestContext.Current.CancellationToken);
        }

        protected async Task<HotelResponseDto> SeedHotelAsync(string token, string title = "BananaHotel")
        {
            var adminToken = await GetAdminTokenAsync();

            var dto = new CreateHotelRequestDto
            {
                Title = title,
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/hotel", adminToken, dto);
            response.EnsureSuccessStatusCode();

            var hotel = await response.Content.ReadFromJsonAsync<HotelResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(hotel);
            return hotel!;
        }

        protected async Task<RoomResponseDto> SeedRoomAsync(string token, int hotelId)
        {
            var adminToken = await GetAdminTokenAsync();

            var dto = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = hotelId
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/room", adminToken, dto);
            response.EnsureSuccessStatusCode();

            var room = await response.Content.ReadFromJsonAsync<RoomResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(room);
            return room!;
        }

        protected async Task<GuestResponseDto> SeedGuestAsync(string token, string name = "Bob")
        {
            var dto = new CreateGuestRequestDto
            {
                Name = name,
                Surname = "Beginski",
                PhoneNumber = "89993456789",
                Gender = Gender.Male
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/guest", token, dto);
            response.EnsureSuccessStatusCode();

            var guest = await response.Content.ReadFromJsonAsync<GuestResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(guest);
            return guest!;
        }

        protected async Task<BookingResponseDto> SeedBookingAsync(
            string token,
            int roomId,
            int guestId,
            DateOnly checkIn,
            DateOnly checkOut)
        {
            var dto = new CreateBookingRequestDto
            {
                CheckIn = checkIn,
                CheckOut = checkOut,
                RoomId = roomId,
                GuestId = guestId
            };

            var response = await SendAuthorizedAsync(HttpMethod.Post, "/api/booking", token, dto);
            response.EnsureSuccessStatusCode();

            var booking = await response.Content.ReadFromJsonAsync<BookingResponseDto>(
                cancellationToken: TestContext.Current.CancellationToken);
            Assert.NotNull(booking);
            return booking!;
        }
    }
}