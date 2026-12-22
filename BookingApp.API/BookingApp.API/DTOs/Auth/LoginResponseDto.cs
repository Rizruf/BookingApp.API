namespace BookingApp.API.DTOs.Auth
{
    public record LoginResponseDto(string Token, string? RefreshToken = null);
}
