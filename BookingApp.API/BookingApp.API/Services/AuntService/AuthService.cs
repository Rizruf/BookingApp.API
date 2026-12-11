using BookingApp.API.DTOs.Auth;
using Domain.Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Authentication;

namespace BookingApp.API.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtProvider _jwtProvider;

        public AuthService(AppDbContext context, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;
        }

        public async Task<string?> LoginAsync(LoginRequestDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null) return null;

            var validPassword = _passwordHasher.Verify(request.Password, user.PasswordHash);

            if (!validPassword) return null;

            var token = _jwtProvider.GenerateToken(user);

            return token;
        }

        public async Task<bool> RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null) return false;

            var hashedPassword = _passwordHasher.Generate(request.Password);

            var user = new User(hashedPassword, request.Email, "User");

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
