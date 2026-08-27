namespace Domain.Entities;

public sealed class RefreshToken
{
    public int Id { get; private set; }
    public int AppUserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? RevokedAtUtc { get; private set; }
    public AppUser AppUser { get; private set; } = null!;

    private RefreshToken() { }

    public RefreshToken(int appUserId, string tokenHash, DateTime expiresAtUtc)
    {
        AppUserId = appUserId;
        TokenHash = tokenHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public bool IsActive => RevokedAtUtc is null && ExpiresAtUtc > DateTime.UtcNow;
    public void Revoke() => RevokedAtUtc = DateTime.UtcNow;
}
