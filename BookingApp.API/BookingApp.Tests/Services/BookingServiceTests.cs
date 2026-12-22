using BookingApp.API.DTOs.Booking;
using BookingApp.API.Services.BookingService;
using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Tests.Services
{
    public class BookingServiceTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                          .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        private async Task<Room> SeedRoomAsync(AppDbContext context)
        {
            var room = new Room(
                type: "Double",
                price: 150,
                description: "Nice room",
                sleepingPlaces: 2,
                hotelId: 1);

            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            return room;
        }

        private async Task<Guest> SeedGuestAsync(AppDbContext context)
        {
            var guest = new Guest(
                name: "Bob",
                surname: "Beginski",
                phoneNumber: "89993456789",
                gender: Gender.Male);

            await context.Guests.AddAsync(guest, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            return guest;
        }

        [Fact]
        public async Task CreateBookingAsync_WhenRequestIsValid_SavesAndReturnsBooking()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);
            var sut = new BookingService(context);

            var request = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 25),
                CheckOut = new DateOnly(2026, 12, 30),
                GuestId = guest1.Id,
                RoomId = room1.Id
            };

            var result = await sut.CreateBookingAsync(request);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(request.CheckIn, result.CheckIn);
            Assert.Equal(request.CheckOut, result.CheckOut);
            Assert.Equal(request.GuestId, result.GuestId);
            Assert.Equal(request.RoomId, result.RoomId);

            var bookingInDb = await context.Bookings.FirstOrDefaultAsync(b => b.Id == result.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(bookingInDb);
            Assert.Equal(request.CheckIn, bookingInDb.CheckIn);
            Assert.Equal(request.CheckOut, bookingInDb.CheckOut);
            Assert.Equal(request.GuestId, bookingInDb.GuestId);
            Assert.Equal(request.RoomId, bookingInDb.RoomId);
        }

        [Fact]
        public async Task GetBookingByIdAsync_WhenBookingDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new BookingService(context);

            var result = await sut.GetBookingByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetBookingByIdAsync_WhenBookingExists_ReturnsBookingDto()
        {
            using var context = CreateDbContext();

            var booking = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: 1,
                roomId: 1);

            await context.Bookings.AddAsync(booking, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new BookingService(context);

            var result = await sut.GetBookingByIdAsync(booking.Id);

            Assert.NotNull(result);
            Assert.Equal(booking.Id, result.Id);
            Assert.Equal(booking.CheckIn, result.CheckIn);
            Assert.Equal(booking.CheckOut, result.CheckOut);
            Assert.Equal(booking.GuestId, result.GuestId);
            Assert.Equal(booking.RoomId, result.RoomId);
        }

        [Fact]
        public async Task GetBookingsAsync_WhenBookingsExist_ReturnsAllBookings()
        {
            using var context = CreateDbContext();

            var booking1 = new Booking(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), 1, 1);
            var booking2 = new Booking(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15), 2, 2);

            await context.Bookings.AddRangeAsync(booking1, booking2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new BookingService(context);

            var result = await sut.GetBookingsAsync();

            Assert.NotNull(result);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, b => b.Id == booking1.Id);
            Assert.Contains(result.Items, b => b.Id == booking2.Id);
        }

        [Fact]
        public async Task GetBookingsAsync_WhenNoBookings_ReturnsEmptyList()
        {
            using var context = CreateDbContext();
            var sut = new BookingService(context);

            var result = await sut.GetBookingsAsync();

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenBookingExists_ReturnsUpdatedBookingDto()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room2 = await SeedRoomAsync(context);

            var booking = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var updateRequest = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = guest2.Id,
                RoomId = room2.Id
            };

            var sut = new BookingService(context);

            var result = await sut.UpdateBookingAsync(booking.Id, updateRequest);

            Assert.NotNull(result);
            Assert.Equal(booking.Id, result.Id);
            Assert.Equal(updateRequest.CheckIn, result.CheckIn);
            Assert.Equal(updateRequest.CheckOut, result.CheckOut);
            Assert.Equal(updateRequest.GuestId, result.GuestId);
            Assert.Equal(updateRequest.RoomId, result.RoomId);

            var updatedInDb = await context.Bookings.FirstOrDefaultAsync(b => b.Id == booking.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(updatedInDb);
            Assert.Equal(updateRequest.CheckIn, updatedInDb.CheckIn);
            Assert.Equal(updateRequest.CheckOut, updatedInDb.CheckOut);
            Assert.Equal(updateRequest.GuestId, updatedInDb.GuestId);
            Assert.Equal(updateRequest.RoomId, updatedInDb.RoomId);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenBookingDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new BookingService(context);

            var updateRequest = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = 2,
                RoomId = 2
            };

            var result = await sut.UpdateBookingAsync(9999, updateRequest);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteBookingByIdAsync_WhenBookingExists_ReturnsTrueAndDeletesBooking()
        {
            using var context = CreateDbContext();

            var booking = new Booking(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), 1, 1);

            await context.Bookings.AddAsync(booking, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new BookingService(context);

            var result = await sut.DeleteBookingByIdAsync(booking.Id);

            var deletedBooking = await context.Bookings.FirstOrDefaultAsync(b => b.Id == booking.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.True(result);
            Assert.Null(deletedBooking);
        }

        [Fact]
        public async Task DeleteBookingByIdAsync_WhenBookingDoesNotExist_ReturnsFalse()
        {
            using var context = CreateDbContext();
            var sut = new BookingService(context);

            var result = await sut.DeleteBookingByIdAsync(9999);

            Assert.False(result);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenRoomIsAlreadyBookedForTheseDates_ReturnsNull()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.CreateBookingAsync(request2);

            Assert.Null(result);

            var bookingsCount = await context.Bookings.CountAsync(TestContext.Current.CancellationToken);
            Assert.Equal(1, bookingsCount);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenDatesPartiallyOverlap_ReturnsNull()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 4),
                CheckOut = new DateOnly(2026, 12, 8),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.CreateBookingAsync(request2);

            Assert.Null(result);

            var bookingsCount = await context.Bookings.CountAsync(TestContext.Current.CancellationToken);
            Assert.Equal(1, bookingsCount);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenNewBookingCoversOldBooking_ReturnsNull()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 3),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 10),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.CreateBookingAsync(request2);

            Assert.Null(result);

            var bookingsCount = await context.Bookings.CountAsync(TestContext.Current.CancellationToken);
            Assert.Equal(1, bookingsCount);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenCheckOutEqualsNewCheckIn_SavesAndReturnsBooking()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 5),
                CheckOut = new DateOnly(2026, 12, 10),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.CreateBookingAsync(request2);

            Assert.NotNull(result);
            Assert.Equal(request2.CheckIn, result.CheckIn);
            Assert.Equal(request2.CheckOut, result.CheckOut);

            var bookingsCount = await context.Bookings.CountAsync(TestContext.Current.CancellationToken);
            Assert.Equal(2, bookingsCount);
        }

        [Fact]
        public async Task CreateBookingAsync_WhenTwoDifferentRooms_SavesAndReturnsBooking()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);
            var room2 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = guest1.Id,
                RoomId = room2.Id
            };

            var sut = new BookingService(context);

            var result = await sut.CreateBookingAsync(request2);

            Assert.NotNull(result);

            var bookingsCount = await context.Bookings.CountAsync(TestContext.Current.CancellationToken);
            Assert.Equal(2, bookingsCount);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenDatesOverlapOtherBooking_ThrowsInvalidOperationException()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            var booking2 = new Booking(
                checkIn: new DateOnly(2026, 12, 10),
                checkOut: new DateOnly(2026, 12, 15),
                guestId: guest2.Id,
                roomId: room1.Id);

            await context.Bookings.AddRangeAsync(booking1, booking2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 3),
                CheckOut = new DateOnly(2026, 12, 7),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.UpdateBookingAsync(booking2.Id, request2));

            var bookingInDb = await context.Bookings.FirstOrDefaultAsync(b => b.Id == booking2.Id, TestContext.Current.CancellationToken);

            Assert.NotNull(bookingInDb);
            Assert.Equal(new DateOnly(2026, 12, 10), bookingInDb.CheckIn);
            Assert.Equal(new DateOnly(2026, 12, 15), bookingInDb.CheckOut);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenDatesDoNotOverlapOtherBooking_ReturnsUpdatedBookingDto()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            var booking2 = new Booking(
                checkIn: new DateOnly(2026, 12, 10),
                checkOut: new DateOnly(2026, 12, 15),
                guestId: guest2.Id,
                roomId: room1.Id);

            await context.Bookings.AddRangeAsync(booking1, booking2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 16),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.UpdateBookingAsync(booking2.Id, request2);

            Assert.NotNull(result);
            Assert.Equal(booking2.Id, result.Id);
            Assert.Equal(request2.CheckIn, result.CheckIn);
            Assert.Equal(request2.CheckOut, result.CheckOut);
            Assert.Equal(request2.GuestId, result.GuestId);
            Assert.Equal(request2.RoomId, result.RoomId);

            var bookingInDb = await context.Bookings.FirstOrDefaultAsync(b => b.Id == booking2.Id, TestContext.Current.CancellationToken);
            Assert.NotNull(bookingInDb);
            Assert.Equal(request2.CheckIn, bookingInDb.CheckIn);
            Assert.Equal(request2.CheckOut, bookingInDb.CheckOut);
            Assert.Equal(request2.GuestId, bookingInDb.GuestId);
            Assert.Equal(request2.RoomId, bookingInDb.RoomId);
        }

        [Fact]
        public async Task UpdateBookingAsync_WhenUpdatingOwnBookingToOverlapItself_ReturnsUpdatedBookingDto()
        {
            using var context = CreateDbContext();
            var guest1 = await SeedGuestAsync(context);
            var guest2 = await SeedGuestAsync(context);
            var room1 = await SeedRoomAsync(context);

            var booking1 = new Booking(
                checkIn: new DateOnly(2026, 12, 1),
                checkOut: new DateOnly(2026, 12, 5),
                guestId: guest1.Id,
                roomId: room1.Id);

            await context.Bookings.AddAsync(booking1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var request2 = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 2),
                CheckOut = new DateOnly(2026, 12, 6),
                GuestId = guest2.Id,
                RoomId = room1.Id
            };

            var sut = new BookingService(context);

            var result = await sut.UpdateBookingAsync(booking1.Id, request2);

            Assert.NotNull(result);
            Assert.Equal(booking1.Id, result.Id);
            Assert.Equal(request2.CheckIn, result.CheckIn);
            Assert.Equal(request2.CheckOut, result.CheckOut);
            Assert.Equal(request2.GuestId, result.GuestId);
            Assert.Equal(request2.RoomId, result.RoomId);

            var bookingInDb = await context.Bookings.FirstOrDefaultAsync(b => b.Id == booking1.Id, TestContext.Current.CancellationToken);

            Assert.NotNull(bookingInDb);
            Assert.Equal(request2.CheckIn, bookingInDb.CheckIn);
            Assert.Equal(request2.CheckOut, bookingInDb.CheckOut);
            Assert.Equal(request2.GuestId, bookingInDb.GuestId);
            Assert.Equal(request2.RoomId, bookingInDb.RoomId);
        }

        [Fact]
        public async Task GetBookingsAsync_WhenFilterByRoomId_ReturnsOnlyMatching()
        {
            using var context = CreateDbContext();
            var room1 = await SeedRoomAsync(context);
            var room2 = await SeedRoomAsync(context);
            var guest = await SeedGuestAsync(context);

            await context.Bookings.AddRangeAsync(
                new Booking(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), guest.Id, room1.Id),
                new Booking(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15), guest.Id, room2.Id));
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new BookingService(context);
            var result = await sut.GetBookingsAsync(roomId: room1.Id);

            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal(room1.Id, result.Items.Single().RoomId);
        }
    }
}