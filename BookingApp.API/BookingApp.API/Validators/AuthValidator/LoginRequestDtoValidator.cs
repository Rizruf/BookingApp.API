using BookingApp.API.DTOs.Auth;
using FluentValidation;

namespace BookingApp.API.Validators.AuthValidator
{
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestDtoValidator()
        {
            RuleFor(l => l.Email)
                .NotEmpty();

            RuleFor(r => r.Password)
                .NotEmpty();
        }
    }
}
