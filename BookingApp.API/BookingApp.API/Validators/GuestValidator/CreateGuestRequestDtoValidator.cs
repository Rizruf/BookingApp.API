using BookingApp.API.DTOs.Guest;
using FluentValidation;

namespace BookingApp.API.Validators.GuestValidator
{
    public class CreateGuestRequestDtoValidator : AbstractValidator<CreateGuestRequestDto>
    {
        public CreateGuestRequestDtoValidator()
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
