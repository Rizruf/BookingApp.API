using FluentValidation;
using BookingApp.API.DTOs.Guest;

namespace BookingApp.API.Validators.GuestValidator
{
    public class UpdateGuestRequestDtoValidator : AbstractValidator<UpdateGuestRequestDto>
    {
        public UpdateGuestRequestDtoValidator()
        {
            RuleFor(g => g.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(g => g.Surname)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(g => g.PhoneNumber)
                .NotEmpty()
                .Matches(@"^\+?\d{ 10,15}$");

            RuleFor(g => g.Gender)
                .IsInEnum();
        }
    }
}
