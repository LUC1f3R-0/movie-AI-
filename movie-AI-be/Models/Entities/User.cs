using movie_AI_BE.Enums;

namespace movie_AI_BE.Entities;

public sealed class User
{
    public int Id { get; set; } 
    public Guid UserUuid { get; set; }
    public string? Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    public string? TempOtpHashed { get; set; } = string.Empty;
    public RoleType Role { get; set; } = RoleType.Member;
    public StatusTypes Status { get; set; } = StatusTypes.Deactivate;
    public bool IsVerified { get; set; } = false;
    
    public DateTimeOffset? TempOtpTimeOut { get; set; }
    public DateTimeOffset? OtpExpiredAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();

    public bool CanAccessSystem => Status == StatusTypes.Active && IsVerified;
}