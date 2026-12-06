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
    
    public DateTimeOffset Expired_atutc { get; set; }
    public DateTimeOffset Created_atutc { get; set; }
    public DateTimeOffset Updated_atutc { get; set; }
    public DateTimeOffset? Revoked_atutc { get; set; }

    // Navigation property
    public User User { get; set; } = null!;
}