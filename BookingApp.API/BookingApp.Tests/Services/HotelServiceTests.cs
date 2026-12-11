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

            var hotel1 = new Hotel
            (title: "BananaHotel",
             description: "Nice Hotel",
             rating: 8.7,
             address: "bivola 99a");

            var hotel2 = new Hotel
            (title: "OrangeHotel",
             description: "Big Hotel",
             rating: 9.7,
             address: "bivola 65a");

            await context.Hotels.AddRangeAsync(hotel1, hotel2);
            await context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync();

            Assert.NotNull(result);
            Assert.Contains(result, h => h.Id == hotel1.Id);
            Assert.Contains(result, h => h.Id == hotel2.Id);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetHotelsAsync_WhenNoHotels_ReturnsEmptyList()
        {
            using var context = CreateDbContext();

            var sut = new HotelService(context);

            var result = await sut.GetHotelsAsync();

            Assert.NotNull(result);
            Assert.Empty(result);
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
    }
}
