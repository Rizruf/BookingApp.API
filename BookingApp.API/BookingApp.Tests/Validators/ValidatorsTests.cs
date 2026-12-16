using BookingApp.API.DTOs.Auth;
using BookingApp.API.DTOs.Booking;
using BookingApp.API.DTOs.Guest;
using BookingApp.API.DTOs.Hotel;
using BookingApp.API.DTOs.Room;
using BookingApp.API.Validators.AuthValidator;
using BookingApp.API.Validators.BookingValidator;
using BookingApp.API.Validators.GuestValidator;
using BookingApp.API.Validators.HotelValidator;
using BookingApp.API.Validators.RoomValidator;
using Domain.Enums;
using FluentValidation.TestHelper;

namespace BookingApp.Tests.Validators
{
    public class HotelValidatorTests
    {
        private readonly CreateHotelRequestDtoValidator _createValidator = new();
        private readonly UpdateHotelRequestDtoValidator _updateValidator = new();

        [Fact]
        public void Create_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new CreateHotelRequestDto
            {
                Title = "BananaHotel",
                Address = "bivola 99a",
                Description = "Nice Hotel",
                Rating = 8.7
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Create_WhenTitleAndAddressEmptyAndRatingOutOfRange_ReturnsErrors()
        {
            var dto = new CreateHotelRequestDto
            {
                Title = "",
                Address = "",
                Description = "test",
                Rating = 99
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Title);
            result.ShouldHaveValidationErrorFor(x => x.Address);
            result.ShouldHaveValidationErrorFor(x => x.Rating);
        }

        [Fact]
        public void Update_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new UpdateHotelRequestDto
            {
                Title = "AnanasHotel",
                Address = "bivola 77a",
                Description = "Green Hotel",
                Rating = 8.3
            };

            var result = _updateValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    public class RoomValidatorTests
    {
        private readonly CreateRoomRequestDtoValidator _createValidator = new();
        private readonly UpdateRoomRequestDtoValidator _updateValidator = new();

        [Fact]
        public void Create_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new CreateRoomRequestDto
            {
                Type = "Double",
                Price = 150,
                Description = "Nice room",
                SleepingPlaces = 2,
                HotelId = 1
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Create_WhenPriceAndSleepingPlacesNotPositive_ReturnsErrors()
        {
            var dto = new CreateRoomRequestDto
            {
                Type = "",
                Price = 0,
                Description = "Nice room",
                SleepingPlaces = 0,
                HotelId = 0
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Type);
            result.ShouldHaveValidationErrorFor(x => x.Price);
            result.ShouldHaveValidationErrorFor(x => x.SleepingPlaces);
            result.ShouldHaveValidationErrorFor(x => x.HotelId);
        }

        [Fact]
        public void Update_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new UpdateRoomRequestDto
            {
                Type = "Lux",
                Price = 300,
                Description = "Luxury room",
                SleepingPlaces = 4,
                HotelId = 2
            };

            var result = _updateValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    public class GuestValidatorTests
    {
        private readonly CreateGuestRequestDtoValidator _createValidator = new();
        private readonly UpdateGuestRequestDtoValidator _updateValidator = new();

        [Fact]
        public void Create_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new CreateGuestRequestDto
            {
                Name = "Bob",
                Surname = "Beginski",
                PhoneNumber = "+79993456789",
                Gender = Gender.Male
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Create_WhenPhoneInvalidAndGenderInvalid_ReturnsErrors()
        {
            var dto = new CreateGuestRequestDto
            {
                Name = "",
                Surname = "",
                PhoneNumber = "abc",
                Gender = (Gender)999
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Name);
            result.ShouldHaveValidationErrorFor(x => x.Surname);
            result.ShouldHaveValidationErrorFor(x => x.PhoneNumber);
            result.ShouldHaveValidationErrorFor(x => x.Gender);
        }

        [Fact]
        public void Update_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new UpdateGuestRequestDto
            {
                Name = "Rob",
                Surname = "Seginski",
                PhoneNumber = "89793456789",
                Gender = Gender.Female
            };

            var result = _updateValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }

    public class BookingValidatorTests
    {
        private readonly CreateBookingRequestDtoValidator _createValidator = new();
        private readonly UpdateBookingRequestDtoValidator _updateValidator = new();

        [Fact]
        public void Create_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 1),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 2
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Create_WhenCheckOutBeforeCheckInAndIdsInvalid_ReturnsErrors()
        {
            var dto = new CreateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 10),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 0,
                RoomId = 0
            };

            var result = _createValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.CheckOut);
            result.ShouldHaveValidationErrorFor(x => x.GuestId);
            result.ShouldHaveValidationErrorFor(x => x.RoomId);
        }

        [Fact]
        public void Update_WhenCheckOutEqualsCheckIn_ReturnsError()
        {
            var dto = new UpdateBookingRequestDto
            {
                CheckIn = new DateOnly(2026, 12, 5),
                CheckOut = new DateOnly(2026, 12, 5),
                GuestId = 1,
                RoomId = 1
            };

            var result = _updateValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.CheckOut);
        }
    }

    public class AuthValidatorTests
    {
        private readonly RegisterRequestDtoValidator _registerValidator = new();
        private readonly LoginRequestDtoValidator _loginValidator = new();

        [Fact]
        public void Register_WhenDtoIsValid_ReturnsNoErrors()
        {
            var dto = new RegisterRequestDto("test@test.com", "password123");

            var result = _registerValidator.TestValidate(dto);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Register_WhenEmailInvalidAndPasswordShort_ReturnsErrors()
        {
            var dto = new RegisterRequestDto("not-an-email", "123");

            var result = _registerValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Email);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }

        [Fact]
        public void Login_WhenFieldsEmpty_ReturnsErrors()
        {
            var dto = new LoginRequestDto("", "");

            var result = _loginValidator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Email);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }
    }
}