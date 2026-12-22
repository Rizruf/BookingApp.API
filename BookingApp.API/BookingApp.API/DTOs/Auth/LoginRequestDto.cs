namespace BookingApp.API.DTOs.Auth
{
    public record LoginRequestDto(string Email, string Password);

    public record RefreshTokenRequestDto(string RefreshToken);
}
