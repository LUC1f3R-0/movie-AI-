using movie_AI_BE.Entities;

namespace movie_AI_BE.Security.Interface;

public sealed record IssuedToken
(
    string Value,
    DateTimeOffset ExpiresAtUtc
);

public interface ITokenService
{
    IssuedToken GenerateAccessToken(User user, Guid sessionUuid);

    IssuedToken GenerateRefreshToken();

    IssuedToken GenerateRefreshToken(DateTimeOffset expiresAtUtc);
}