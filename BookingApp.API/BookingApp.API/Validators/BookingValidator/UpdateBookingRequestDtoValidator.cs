using BookingApp.API.DTOs.Booking;
using FluentValidation;

namespace BookingApp.API.Validators.BookingValidator
{
    public class UpdateBookingRequestDtoValidator : AbstractValidator<UpdateBookingRequestDto>
    {
        public UpdateBookingRequestDtoValidator()
        {
            RuleFor(b => b.CheckIn)
                .NotEmpty();

            RuleFor(b => b.CheckOut)
                .GreaterThan(c => c.CheckIn);

            RuleFor(b => b.GuestId)
                .GreaterThan(0);

            RuleFor(b => b.RoomId)
                .GreaterThan(0);
        }
    }
}
