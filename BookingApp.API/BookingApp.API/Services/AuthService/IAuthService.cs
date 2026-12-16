using BookingApp.API.DTOs.Auth;

namespace BookingApp.API.Services.AuthService
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequestDto request);
        Task<string?> LoginAsync(LoginRequestDto request);
    }
}
