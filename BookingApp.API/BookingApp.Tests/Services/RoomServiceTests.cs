using BookingApp.API.DTOs.Room;
using BookingApp.API.Services.RoomService;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Tests.Services
{
    public class RoomServiceTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        private async Task<Hotel> SeedHotelAsync(AppDbContext context)
        {
            var hotel = new Hotel(
                title: "BananaHotel",
                description: "Nice Hotel",
                rating: 8.7,
                address: "bivola 99a");

            await context.Hotels.AddAsync(hotel, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            return hotel;
        }

        [Fact]
        public async Task CreateRoomAsync_WhenRequestIsValid_SavesAndReturnsRoom()
        {
            using var context = CreateDbContext();
            var hotel = await SeedHotelAsync(context);
            var sut = new RoomService(context);

            var request = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = hotel.Id
            };

            var result = await sut.CreateRoomAsync(request);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(request.Type, result.Type);
            Assert.Equal(request.Price, result.Price);
            Assert.Equal(request.Description, result.Description);
            Assert.Equal(request.SleepingPlaces, result.SleepingPlaces);
            Assert.Equal(request.HotelId, result.HotelId);

            var roomInDb = await context.Rooms.FirstOrDefaultAsync(r => r.Id == result.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(roomInDb);
            Assert.Equal(request.Type, roomInDb.Type);
            Assert.Equal(request.Price, roomInDb.Price);
            Assert.Equal(request.Description, roomInDb.Description);
            Assert.Equal(request.SleepingPlaces, roomInDb.SleepingPlaces);
            Assert.Equal(request.HotelId, roomInDb.HotelId);
        }

        [Fact]
        public async Task GetRoomByIdAsync_WhenRoomDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new RoomService(context);

            var result = await sut.GetRoomByIdAsync(99999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetRoomByIdAsync_WhenRoomExists_ReturnsRoomDto()
        {
            using var context = CreateDbContext();

            var room = new Room(
                type: "Double",
                price: 150,
                description: "Nice room",
                sleepingPlaces: 2,
                hotelId: 1);

            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new RoomService(context);

            var result = await sut.GetRoomByIdAsync(room.Id);

            Assert.NotNull(result);
            Assert.Equal(room.Id, result.Id);
            Assert.Equal(room.Type, result.Type);
            Assert.Equal(room.Price, result.Price);
            Assert.Equal(room.Description, result.Description);
            Assert.Equal(room.SleepingPlaces, result.SleepingPlaces);
            Assert.Equal(room.HotelId, result.HotelId);
        }

        [Fact]
        public async Task GetRoomsAsync_WhenRoomsExist_ReturnsAllRooms()
        {
            using var context = CreateDbContext();

            var room1 = new Room("Double", 150, "Nice room 1", 2, 1);
            var room2 = new Room("Single", 100, "Nice room 2", 1, 2);

            await context.Rooms.AddRangeAsync(room1, room2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new RoomService(context);

            var result = await sut.GetRoomsAsync();

            Assert.NotNull(result.Items);
            Assert.Equal(2, result.Items.Count);
            Assert.Contains(result.Items, r => r.Id == room1.Id);
            Assert.Contains(result.Items, r => r.Id == room2.Id);
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetRoomsAsync_WhenNoRooms_ReturnsEmptyList()
        {
            using var context = CreateDbContext();
            var sut = new RoomService(context);

            var result = await sut.GetRoomsAsync();

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
        }

        [Fact]
        public async Task UpdateRoomAsync_WhenRoomExists_ReturnsUpdatedRoomDto()
        {
            using var context = CreateDbContext();
            var hotel = await SeedHotelAsync(context);
            var hotel2 = await SeedHotelAsync(context);

            var room = new Room(
                type: "Double",
                price: 150,
                description: "Nice room",
                sleepingPlaces: 2,
                hotelId: hotel.Id);

            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var updateRequest = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = hotel2.Id
            };

            var sut = new RoomService(context);

            var result = await sut.UpdateRoomAsync(room.Id, updateRequest);

            Assert.NotNull(result);
            Assert.Equal(room.Id, result.Id);
            Assert.Equal(updateRequest.Type, result.Type);
            Assert.Equal(updateRequest.Price, result.Price);
            Assert.Equal(updateRequest.Description, result.Description);
            Assert.Equal(updateRequest.SleepingPlaces, result.SleepingPlaces);
            Assert.Equal(updateRequest.HotelId, result.HotelId);

            var updatedInDb = await context.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(updatedInDb);
            Assert.Equal(updateRequest.Type, updatedInDb.Type);
            Assert.Equal(updateRequest.Price, updatedInDb.Price);
            Assert.Equal(updateRequest.Description, updatedInDb.Description);
            Assert.Equal(updateRequest.SleepingPlaces, updatedInDb.SleepingPlaces);
            Assert.Equal(updateRequest.HotelId, updatedInDb.HotelId);
        }

        [Fact]
        public async Task UpdateRoomAsync_WhenRoomDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new RoomService(context);

            var updateRequest = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 2
            };

            var result = await sut.UpdateRoomAsync(99999, updateRequest);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteRoomByIdAsync_WhenRoomExists_ReturnsTrueAndDeletesRoom()
        {
            using var context = CreateDbContext();

            var room = new Room("Double", 150, "Nice room", 2, 1);

            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new RoomService(context);

            var result = await sut.DeleteRoomByIdAsync(room.Id);

            var deletedRoom = await context.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.True(result);
            Assert.Null(deletedRoom);
        }

        [Fact]
        public async Task DeleteRoomByIdAsync_WhenRoomDoesNotExist_ReturnsFalse()
        {
            using var context = CreateDbContext();
            var sut = new RoomService(context);

            var result = await sut.DeleteRoomByIdAsync(99999);

            Assert.False(result);
        }

        [Fact]
        public async Task CreateRoomAsync_WhenHotelDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();
            var sut = new RoomService(context);

            var request = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 99999
            };

            var result = await sut.CreateRoomAsync(request);

            Assert.Null(result);
            Assert.Empty(context.Rooms);
        }

        [Fact]
        public async Task UpdateRoomAsync_WhenHotelDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();

            var hotel = await SeedHotelAsync(context);

            var room = new Room("Double", 150, "Nice room", 2, hotel.Id);

            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var updateRequest = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 99999
            };

            var sut = new RoomService(context);

            var result = await sut.UpdateRoomAsync(room.Id, updateRequest);

            Assert.Null(result);

            var roomInDb = await context.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id, TestContext.Current.CancellationToken);
            Assert.NotNull(roomInDb);
            Assert.Equal("Double", roomInDb.Type);
            Assert.Equal(150, roomInDb.Price);
        }

        [Fact]
        public async Task GetRoomsAsync_WhenHotelIdFilterProvided_ReturnsOnlyRoomsOfHotel()
        {
            using var context = CreateDbContext();
            var hotel1 = await SeedHotelAsync(context);
            var hotel2 = await SeedHotelAsync(context);

            await context.Rooms.AddRangeAsync(
                new Room("Single", 100, "R1", 1, hotel1.Id),
                new Room("Double", 200, "R2", 2, hotel1.Id),
                new Room("Lux", 500, "R3", 4, hotel2.Id));
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new RoomService(context);
            var result = await sut.GetRoomsAsync(hotelId: hotel1.Id);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.All(result.Items, r => Assert.Equal(hotel1.Id, r.HotelId));
        }

        [Fact]
        public async Task DeleteRoomByIdAsync_WhenRoomHasBookings_ThrowsInvalidOperationException()
        {
            using var context = CreateDbContext();
            var hotel = await SeedHotelAsync(context);
            var room = new Room("Double", 150, "Nice room", 2, hotel.Id);
            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var booking = new Booking(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 5), 1, room.Id);
            await context.Bookings.AddAsync(booking, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new RoomService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.DeleteRoomByIdAsync(room.Id));

            Assert.NotNull(await context.Rooms.FirstOrDefaultAsync(r => r.Id == room.Id, TestContext.Current.CancellationToken));
        }
    }
}