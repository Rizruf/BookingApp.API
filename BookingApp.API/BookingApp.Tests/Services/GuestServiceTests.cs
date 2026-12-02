using BookingApp.API.DTOs.Guests;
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

            var guest1 = new Guest(
                name: "Bob",
                surname: "Beginski",
                phoneNumber: "89993456789",
                gender: Gender.Male);

            var guest2 = new Guest(
                name: "Babo",
                surname: "Amaginski",
                phoneNumber: "89793486701",
                gender: Gender.Male);

            await context.Guests.AddRangeAsync(guest1, guest2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new GuestService(context);

            var result = await sut.GetGuestsAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetGuestsAsync_WhenNoGuests_ReturnsEmptyList()
        {
            using var context = CreateDbContext();
            var sut = new GuestService(context);

            var result = await sut.GetGuestsAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task UpdateGuestAsync_WhenGuestExists_ReturnsUpdatedGuestDto()
        {
            using var context = CreateDbContext();

            var guest1 = new Guest(
                name: "Bob",
                surname: "Beginski",
                phoneNumber: "89993456789",
                gender: Gender.Male);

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

            var result = await sut.UpdateGuestAsync(9999, updateRequest);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteGuestByIdAsync_WhenGuestExists_ReturnsTrueAndDeletesGuest()
        {
            using var context = CreateDbContext();

            var guest1 = new Guest(
                name: "Bob",
                surname: "Beginski",
                phoneNumber: "89993456789",
                gender: Gender.Male);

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

    }
}
