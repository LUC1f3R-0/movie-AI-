using System.Security.Cryptography;
using System.Text;
using movie_AI_BE.AuthenticationResponses;
using movie_AI_BE.Entities;
using movie_AI_BE.Exceptions;
using movie_AI_BE.Repository.Interface;
using movie_AI_BE.Security.Interface;
using movie_AI_BE.Services.Interface;

namespace movie_AI_BE.Services;

public sealed class TokenRefreshService : ITokenRefreshService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ITokenService _tokenService;
    private readonly IAuthRepository _authRepository;

    int value = 1;
    
    public TokenRefreshService(ISessionRepository SessionRepository, ITokenService tokenService, IAuthRepository authRepository)
    {
        _sessionRepository = SessionRepository;
        _tokenService = tokenService;
        _authRepository = authRepository;
    }

    public async Task<RefrehedTokenResponse> RefreshToken(string token, CancellationToken ct)
    {
        
        if (string.IsNullOrWhiteSpace(token))
        {
            for(; true; value++)
            {
                Console.WriteLine("----------------------------------------------"+value+"----------------------------------------------");
            }
            
            Console.WriteLine("this is running");
            throw new UnauthorizedException("Invalid refresh token.");
        }
        var refeshSecret = HashToken(token);
        var session = await _sessionRepository.GetSessionByHashAsync(refeshSecret, ct);
        if (session is null || session.Revoked_atutc is not null || session.Expired_atutc <= DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedException("Invalid or Expired token.");
        }

        var newRefreshedToken = _tokenService.GenerateRefreshToken(session.Expired_atutc);

        var now = DateTimeOffset.UtcNow;

        session.RefreshTokenHash = HashToken(newRefreshedToken.Value);
        session.Updated_atutc = now;

        var user = await _authRepository.GetUserById(session.UserId, ct);

        if (user is null)
        {
            throw new UnauthorizedException("Invalid session.");
        }

        await _sessionRepository.UpdateSessionAsync(session, ct);
        var newAccessToken = _tokenService.GenerateAccessToken(user, session.SessionUuid);

        return new RefrehedTokenResponse
        (
            user.UserUuid,
            user.Name,
            user.Email,
            user.Role,
            user.Status,
            user.IsVerified,

            newAccessToken.Value,
            newRefreshedToken.Value,
            newAccessToken.ExpiresAtUtc,
            newRefreshedToken.ExpiresAtUtc
        );
    }

    private static string HashToken(string token)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
