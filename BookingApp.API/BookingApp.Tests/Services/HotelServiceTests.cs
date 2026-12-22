using BookingApp.API.DTOs.Hotel;
using BookingApp.API.Services.HotelService;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Tests.Services
{
    public class HotelServiceTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                              .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateHotelAsync_WhenRequestIsValid_SavesAndReturnsHotel()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var request = new CreateHotelRequestDto
            {
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7,
                Title = "BananaHotel"
            };

            var result = await sut.CreateHotelAsync(request);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(request.Address, result.Address);
            Assert.Equal(request.Description, result.Description);
            Assert.Equal(request.Rating, result.Rating);
            Assert.Equal(request.Title, result.Title);

            var hotelInDb = await context.Hotels.FirstOrDefaultAsync(h => h.Id == result.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(hotelInDb);
            Assert.Equal(request.Address, hotelInDb.Address);
            Assert.Equal(request.Description, hotelInDb.Description);
            Assert.Equal(request.Rating, hotelInDb.Rating);
            Assert.Equal(request.Title, hotelInDb.Title);
        }

        [Fact]
        public async Task GetHotelByIdAsync_WhenHotelDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var result = await sut.GetHotelByIdAsync(99999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetHotelByIdAsync_WhenHotelExists_ReturnsHotelDto()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var hotel1 = new Hotel
            (title: "BananaHotel",
             description: "Nice Hotel",
             rating: 8.7,
             address: "bivola 99a");

            await context.Hotels.AddAsync(hotel1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var result = await sut.GetHotelByIdAsync(hotel1.Id);

            Assert.NotNull(result);
            Assert.Equal(hotel1.Id, result.Id);
            Assert.Equal(hotel1.Address, result.Address);
            Assert.Equal(hotel1.Description, result.Description);
            Assert.Equal(hotel1.Rating, result.Rating);
            Assert.Equal(hotel1.Title, result.Title);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenHotelsExist_ReturnsAllHotels()
        {
            using var context = CreateDbContext();

            var hotel1 = new Hotel(
                title: "BananaHotel",
                description: "Nice Hotel",
                rating: 8.7,
                address: "bivola 99a");

            var hotel2 = new Hotel(
                title: "OrangeHotel",
                description: "Big Hotel",
                rating: 9.7,
                address: "bivola 65a");

            await context.Hotels.AddRangeAsync(hotel1, hotel2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync();

            Assert.NotNull(result);
            Assert.Contains(result.Items, h => h.Id == hotel1.Id);
            Assert.Contains(result.Items, h => h.Id == hotel2.Id);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenNoHotels_ReturnsEmptyList()
        {
            using var context = CreateDbContext();
            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync();

            Assert.NotNull(result);
            Assert.Empty(result.Items);
            Assert.Equal(0, result.TotalCount);
            Assert.Equal(0, result.TotalPages);
        }


        [Fact]
        public async Task UpdateHotelAsync_WhenHotelExists_ReturnsUpdatedHotelDto()
        {
            using var context = CreateDbContext();

            var hotel1 = new Hotel
            (title: "BananaHotel",
             description: "Nice Hotel",
             rating: 8.7,
             address: "bivola 99a");

            await context.Hotels.AddAsync(hotel1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var updateHotel1 = new UpdateHotelRequestDto
            {
                Title = "AnanasHotel",
                Description = "Green Hotel",
                Rating = 8.3,
                Address = "bivola 77a"
            };

            var sut = new HotelService(context);

            var result = await sut.UpdateHotelAsync(hotel1.Id, updateHotel1);

            Assert.NotNull(result);
            Assert.Equal(hotel1.Id, result.Id);
            Assert.Equal(updateHotel1.Title, result.Title);
            Assert.Equal(updateHotel1.Description, result.Description);
            Assert.Equal(updateHotel1.Rating, result.Rating);
            Assert.Equal(updateHotel1.Address, result.Address);

            var updateInDb = await context.Hotels.FirstOrDefaultAsync(h => h.Id == result.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.NotNull(updateInDb);
            Assert.Equal(hotel1.Id, updateInDb.Id);
            Assert.Equal(updateHotel1.Title, updateInDb.Title);
            Assert.Equal(updateHotel1.Description, updateInDb.Description);
            Assert.Equal(updateHotel1.Rating, updateInDb.Rating);
            Assert.Equal(updateHotel1.Address, updateInDb.Address);
        }

        [Fact]
        public async Task UpdateHotelAsync_WhenHotelDoesNotExist_ReturnsNull()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var updateHotel1 = new UpdateHotelRequestDto
            {
                Title = "AnanasHotel",
                Description = "Green Hotel",
                Rating = 8.3,
                Address = "bivola 77a"
            };

            var result = await sut.UpdateHotelAsync(99999, updateHotel1);

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteHotelByIdAsync_WhenHotelExists_ReturnsTrueAndDeletesHotel()
        {
            using var context = CreateDbContext();

            var hotel1 = new Hotel
            (title: "BananaHotel",
             description: "Nice Hotel",
             rating: 8.7,
             address: "bivola 99a");

            await context.Hotels.AddAsync(hotel1, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            var result = await sut.DeleteHotelByIdAsync(hotel1.Id);

            var deletedHotel = await context.Hotels.FirstOrDefaultAsync(h => h.Id == hotel1.Id, cancellationToken: TestContext.Current.CancellationToken);

            Assert.True(result);
            Assert.Null(deletedHotel);
        }

        [Fact]
        public async Task DeleteHotelByIdAsync_WhenHotelDoesNotExist_ReturnsFalse()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var result = await sut.DeleteHotelByIdAsync(99999);

            Assert.False(result);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenPageAndPageSizeProvided_ReturnsCorrectPageAndMetadata()
        {
            using var context = CreateDbContext();

            for (int i = 1; i <= 25; i++)
            {
                var hotel = new Hotel(
                    title: $"Hotel {i}",
                    description: $"Desc {i}",
                    rating: 5.0,
                    address: $"Address {i}");

                await context.Hotels.AddAsync(hotel, TestContext.Current.CancellationToken);
            }
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync(page: 2, pageSize: 10);

            Assert.Equal(2, result.Page);
            Assert.Equal(10, result.PageSize);
            Assert.Equal(25, result.TotalCount);
            Assert.Equal(3, result.TotalPages);
            Assert.Equal(10, result.Items.Count);
            Assert.Equal("Hotel 11", result.Items.First().Title);
            Assert.Equal("Hotel 20", result.Items.Last().Title);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenPageOutOfRange_ReturnsEmptyItems()
        {
            using var context = CreateDbContext();

            for (int i = 1; i <= 5; i++)
            {
                var hotel = new Hotel($"Hotel {i}", $"Desc {i}", 5.0, $"Address {i}");
                await context.Hotels.AddAsync(hotel, TestContext.Current.CancellationToken);
            }
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync(page: 10, pageSize: 10);

            Assert.Empty(result.Items);
            Assert.Equal(5, result.TotalCount);
            Assert.Equal(10, result.Page);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenPageSizeExceedsLimit_ClampsTo100()
        {
            using var context = CreateDbContext();
            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync(page: 0, pageSize: 500);

            Assert.Equal(1, result.Page);
            Assert.Equal(100, result.PageSize);
        }

        [Fact]
        public async Task DeleteHotelByIdAsync_WhenHotelHasRooms_ThrowsInvalidOperationException()
        {
            using var context = CreateDbContext();
            var hotel = new Hotel("BananaHotel", "Nice Hotel", 8.7, "bivola 99a");
            await context.Hotels.AddAsync(hotel, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var room = new Room("Double", 150, "Nice room", 2, hotel.Id);
            await context.Rooms.AddAsync(room, TestContext.Current.CancellationToken);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            await Assert.ThrowsAsync<InvalidOperationException>(() => sut.DeleteHotelByIdAsync(hotel.Id));

            Assert.NotNull(await context.Hotels.FirstOrDefaultAsync(h => h.Id == hotel.Id, TestContext.Current.CancellationToken));
        }
    }
}
