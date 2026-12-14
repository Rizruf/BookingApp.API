using BookingApp.API.DTOs.Auth;
using BookingApp.API.Services.AuthService;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.API.Controllers
{
    /// <summary>
    /// Контроллер для регистрации и аутентификации пользователей.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Регистрирует нового пользователя.
        /// </summary>
        /// <param name="requestRegister">Данные для регистрации (email и пароль).</param>
        /// <returns>Сообщение об успешной регистрации.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto requestRegister)
        {
            var isSuccess = await _authService.RegisterAsync(requestRegister);

            if (!isSuccess) return BadRequest("User with this email already exists.");

            return Ok("User registered successfully.");
        }

        /// <summary>
        /// Авторизует пользователя и возвращает JWT-токен.
        /// </summary>
        /// <param name="requestLogin">Email и пароль пользователя.</param>
        /// <returns>JWT-токен для доступа к защищённым эндпоинтам.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto requestLogin)
        {
            var token = await _authService.LoginAsync(requestLogin);

            if (token == null) return Unauthorized("Invalid email or password.");

            return Ok(new LoginResponseDto(token));
        }
    }
}