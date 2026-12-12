
using movie_AI_BE.Enums;

namespace movie_AI_BE.AuthenticationResponses;

public sealed record RefrehedTokenResponse
(
    Guid UserUuid,
    string? Name,
    string Email,
    RoleType Role,
    StatusTypes Status,
    bool IsVerified,

    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt
);