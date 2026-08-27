namespace Domain.Entities;

public sealed class AppUser
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = "User";
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    private AppUser() { }

    public AppUser(string email, string passwordHash, string role = "User")
    {
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        Role = role;
    }
}
