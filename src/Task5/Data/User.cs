using System.Security.Cryptography;

namespace Task5.Data;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public bool EmailConfirmed { get; set; }
    public bool IsBlocked { get; set; }
    public string ConfirmationToken { get; set; } = RandomNumberGenerator.GetHexString(32, lowercase: true);
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string Status => IsBlocked ? "Blocked" : EmailConfirmed ? "Active" : "Unverified";
}
