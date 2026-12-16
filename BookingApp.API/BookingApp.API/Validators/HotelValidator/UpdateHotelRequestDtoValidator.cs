using FluentValidation;
using BookingApp.API.DTOs.Hotel;

namespace BookingApp.API.Validators.HotelValidator
{
    public class UpdateHotelRequestDtoValidator : AbstractValidator<UpdateHotelRequestDto>
    {
        public UpdateHotelRequestDtoValidator()
        {
            RuleFor(h => h.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(h => h.Address)
                .NotEmpty();

            RuleFor(h => h.Description)
                .MaximumLength(1000);

            RuleFor(h => h.Rating)
                .InclusiveBetween(1, 10);
        }
    }
}
