using BookingApp.API.DTOs.Guest;
using BookingApp.API.Services.GuestService;
using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Tests.Services
{
    public class GuestServiceTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateGuestAsync_WhenRequestIsValid_SavesAndReturnsGuest()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var request = new CreateGuestRequestDto
            {
                Name = "Bob",
                Surname = "Beginski",
                PhoneNumber = "89993456789",
                Gender = Gender.Male
            };

            var result = await sut.CreateGuestAsync(request);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(request.Name, result.Name);
            Assert.Equal(request.Surname, result.Surname);
            Assert.Equal(request.PhoneNumber, result.PhoneNumber);
            Assert.Equal(request.Gender, result.Gender);

            var guestInDb = await context.Guests.FirstOrDefaultAsync(g => g.Id == result.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(guestInDb);
            Assert.Equal(request.Name, guestInDb.Name);
            Assert.Equal(request.Surname, guestInDb.Surname);
            Assert.Equal(request.PhoneNumber, guestInDb.PhoneNumber);
            Assert.Equal(request.Gender, guestInDb.Gender);
        }

        [Fact]
        public async Task GetGuestByIdAsync_WhenGuestDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var result = await sut.GetGuestByIdAsync(99999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetGuestByIdAsync_WhenGuestExists_ReturnsGuestDto()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var guest1 = new Guest(
                name: "Bob",
                surname: "Beginski",
                phoneNumber: "89993456789",
                gender: Gender.Male);

            await context.Guests.AddAsync(guest1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var result = await sut.GetGuestByIdAsync(guest1.Id);

            Assert.NotNull(result);
            Assert.Equal(guest1.Id, result.Id);
            Assert.Equal(guest1.Name, result.Name);
            Assert.Equal(guest1.Surname, result.Surname);
            Assert.Equal(guest1.PhoneNumber, result.PhoneNumber);
            Assert.Equal(guest1.Gender, result.Gender);
        }

        [Fact]
        public async Task GetGuestsAsync_WhenGuestsExist_ReturnsAllGuests()
        {
            using var context = CreateDbContext();

            var guest1 = new Guest("Bob", "Beginski", "89993456789", Gender.Male);
            var guest2 = new Guest("Babo", "Amaginski", "89793486701", Gender.Male);

            await context.Guests.AddRangeAsync(guest1, guest2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);

            var result = await sut.GetGuestsAsync();

            Assert.NotNull(result.Items);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, g => g.Id == guest1.Id);
            Assert.Contains(result.Items, g => g.Id == guest2.Id);
        }

        [Fact]
        public async Task GetGuestsAsync_WhenNoGuests_ReturnsEmptyList()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var result = await sut.GetGuestsAsync();

            Assert.NotNull(result.Items);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            Assert.Equal(0, result.TotalPages);
        }

        [Fact]
        public async Task UpdateGuestAsync_WhenGuestExists_ReturnsUpdatedGuestDto()
        {
            using var context = CreateDbContext();

            var guest1 = new Guest("Bob", "Beginski", "89993456789", Gender.Male);

            await context.Guests.AddAsync(guest1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var updateRequest = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Male
            };

            var sut = new GuestService(context);

            var result = await sut.UpdateGuestAsync(guest1.Id, updateRequest);

            Assert.NotNull(result);
            Assert.Equal(guest1.Id, result.Id);
            Assert.Equal(updateRequest.Name, result.Name);
            Assert.Equal(updateRequest.Surname, result.Surname);
            Assert.Equal(updateRequest.PhoneNumber, result.PhoneNumber);
            Assert.Equal(updateRequest.Gender, result.Gender);

            var updateInDb = await context.Guests.FirstOrDefaultAsync(g => g.Id == guest1.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(updateInDb);
            Assert.Equal(updateRequest.Name, updateInDb.Name);
            Assert.Equal(updateRequest.Surname, updateInDb.Surname);
            Assert.Equal(updateRequest.PhoneNumber, updateInDb.PhoneNumber);
            Assert.Equal(updateRequest.Gender, updateInDb.Gender);
        }

        [Fact]
        public async Task UpdateGuestAsync_WhenGuestDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var updateRequest = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Male
            };

            var result = await sut.UpdateGuestAsync(99999, updateRequest);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestExists_ReturnsTrueAndDeletesGuest()
        {
            using var context = CreateDbContext();

            var guest1 = new Guest("Bob", "Beginski", "89993456789", Gender.Male);

            await context.Guests.AddAsync(guest1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);

            var result = await sut.DeleteGuestByIdAsync(guest1.Id);

            var deletedGuest = await context.Guests.FirstOrDefaultAsync(g => g.Id == guest1.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.True(result);
            Assert.Null(deletedGuest);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestDoesNotExist_ReturnsFalse()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var result = await sut.DeleteGuestByIdAsync(99999);

            Assert.False(result);
        }

        [Fact]
        public async Task GetGuestsAsync_WhenPageAndPageSizeProvided_ReturnsCorrectPage()
        {
            using var context = CreateDbContext();
            for (int i = 1; i <= 15; i++)
            {
                var guest = new Guest($"Name{i}", $"Surname{i}", $"+799900000{i:D2}", Gender.Male);
                await context.Guests.AddAsync(guest, TestContext.Current.CancellationToken);
            }
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);
            var result = await sut.GetGuestsAsync(page: 2, pageSize: 10);

            Assert.Equal(2, result.Page);
            Assert.Equal(10, result.PageSize);
            Assert.Equal(15, result.TotalCount);
            Assert.Equal(2, result.TotalPages);
            Assert.Equal(5, result.Items.Count);
        }

        [Fact]
        public async Task GetGuestsAsync_WhenSortBySurnameDescending_ReturnsOrdered()
        {
            using var context = CreateDbContext();
            await context.Guests.AddRangeAsync(
                new Guest("A", "Alpha", "+79990000001", Gender.Male),
                new Guest("B", "Zeta", "+79990000002", Gender.Male),
                new Guest("C", "Beta", "+79990000003", Gender.Male));
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);
            var result = await sut.GetGuestsAsync(sortBy: "surname", descending: true);

            Assert.Equal("Zeta", result.Items.First().Surname);
            Assert.Equal("Alpha", result.Items.Last().Surname);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestHasBookings_ThrowsInvalidOperationException()
        {
            using var context = CreateDbContext();
            var guest = new Guest("Bob", "Beginski", "89993456789", Gender.Male);
            await context.Guests.AddAsync(guest, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var booking = new Booking(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), guest.Id, 1);
            await context.Bookings.AddAsync(booking, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.DeleteGuestByIdAsync(guest.Id));

            Assert.NotNull(await context.Guests.FirstOrDefaultAsync(g => g.Id == guest.Id, TestContext.Current.CancellationToken));
        }
    }
}