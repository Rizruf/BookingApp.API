namespace Domain.Entities
{
    public class User
    {
        public int  Id { get; init; }
        public string PasswordHash { get; private set; }
        public string Email { get; private set; }
        public string Role { get; private set; }
        public string? RefreshToken { get; private set; }
        public DateTime? RefreshTokenExpiresAt { get; private set; }

        public void SetRefreshToken(string refreshToken, DateTime expiresAt)
        {
            RefreshToken = refreshToken;
            RefreshTokenExpiresAt = expiresAt;
        }

        public User(string passwordHash, string email, string role)
        {
            PasswordHash = passwordHash;
            Email = email;
            Role = role;
        }
    }
}
