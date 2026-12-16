using FluentValidation;
using BookingApp.API.DTOs.Auth;

namespace BookingApp.API.Validators.AuthValidator
{
    public class RegisterRequestDtoValidator : AbstractValidator<RegisterRequestDto>
    {
        public RegisterRequestDtoValidator() 
        {
            RuleFor(r =>  r.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(r => r.Password)
                .NotEmpty()
                .MinimumLength(6);
        }
    }
}
