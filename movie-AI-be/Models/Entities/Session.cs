namespace movie_AI_BE.Entities;

public sealed class Session
{
    public int Id { get; set; }
    public Guid SessionUuid { get; set; }
    public int UserId { get; set; }
    public string RefreshTokenHash { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? DeviceId { get; set; }
    public string? DeviceName { get; set; }
    
    public DateTimeOffset ExpiredAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }

    // Navigation property
    public User User { get; set; } = null!;
}