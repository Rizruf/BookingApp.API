using BookingApp.API.DTOs.Room;
using FluentValidation;

namespace BookingApp.API.Validators.RoomValidator
{
    public class CreateRoomRequestDtoValidator : AbstractValidator<CreateRoomRequestDto>
    {
        public CreateRoomRequestDtoValidator()
        {
            RuleFor(r => r.Type)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(r => r.Price)
                .GreaterThan(0);

            RuleFor(r => r.Description)
                .MaximumLength(1000);

            RuleFor(r => r.SleepingPlaces)
                .GreaterThan(0);

            RuleFor(r => r.HotelId)
                .GreaterThan(0);
        }
    }
}
