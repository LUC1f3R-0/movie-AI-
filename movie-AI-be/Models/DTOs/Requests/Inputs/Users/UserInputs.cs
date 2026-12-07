using movie_AI_BE.Enums;

namespace movie_AI_BE.Models.DTOs.Responses;

public sealed record UserDto(
    Guid Uuid,
    string? Name,
    string Email,
    RoleType Role,
    StatusTypes Status,
    bool Verified
);