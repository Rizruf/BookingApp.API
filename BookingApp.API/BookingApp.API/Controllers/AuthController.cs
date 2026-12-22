using BookingApp.API.DTOs.Auth;
using BookingApp.API.Services.AuthService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BookingApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        private readonly IAuthService _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto requestRegister)
        {
            var isSuccess = await _authService.RegisterAsync(requestRegister);
            if (!isSuccess) return BadRequest("User with this email already exists.");
            return Ok("User registered successfully.");
        }

        [EnableRateLimiting("LoginPolicy")]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto requestLogin)
        {
            var response = await _authService.LoginAsync(requestLogin);
            if (response == null) return Unauthorized("Invalid email or password.");
            return Ok(response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request)
        {
            var response = await _authService.RefreshTokenAsync(request.RefreshToken);
            if (response == null) return Unauthorized("Invalid or expired refresh token.");
            return Ok(response);
        }
    }
}