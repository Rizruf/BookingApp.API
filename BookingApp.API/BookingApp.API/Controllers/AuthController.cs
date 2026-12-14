using BookingApp.API.DTOs.Auth;
using BookingApp.API.Services.AuthService;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto requestRegister)
        {
            var isSuccess = await _authService.RegisterAsync(requestRegister);

            if (!isSuccess) return BadRequest("User with this email already exists.");

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto requestLogin)
        {
            var token = await _authService.LoginAsync(requestLogin);

            if (token == null) return Unauthorized("Invalid email or password.");

            return Ok(new LoginResponseDto(token));
        }
    }
}