using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using movie_AI_BE.Entities;
using movie_AI_BE.Options;
using movie_AI_BE.Security.Interface;

namespace movie_AI_BE.Services.Security;

public sealed class TokenService : ITokenService
{
    private readonly JwtOptions _options;
    

    public TokenService (IConfiguration configuration)
    {
        _options = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("Jwt configuration is missing");

        if (Encoding.UTF8.GetByteCount(_options.SecretKey) < 32) throw new InvalidOperationException("JWT secret key must be at least 32 bytes.");
        if (_options.AccessTokenExpirationMinute <= 0 || _options.RefreshTokenExpirationDays <= 0) throw new InvalidOperationException("Expiration Times are Missing.");
        if (string.IsNullOrWhiteSpace(_options.Issure)) throw new InvalidOperationException("issure Name is missing.");
        if (string.IsNullOrWhiteSpace(_options.Audience)) throw new InvalidOperationException("Audience Name is missing.");
    }

    public IssuedToken GenerateAccessToken(User user, Guid sessionUuid)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(_options.AccessTokenExpirationMinute);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserUuid.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("role", user.Role.ToString()),
            new("status", user.Status.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Sid, sessionUuid.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var creadentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(
            issuer: _options.Issure,
            audience: _options.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: creadentials
        );
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);
        return new IssuedToken(token, expiresAt);
    }

    public IssuedToken GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(bytes);
        var expiresAt = DateTimeOffset.UtcNow.AddDays(_options.RefreshTokenExpirationDays);
        return new IssuedToken(token, expiresAt);
    }

    public IssuedToken GenerateRefreshToken(DateTimeOffset expiresAtUtc)
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        var token = Convert.ToBase64String(bytes);
        var expiresAt = expiresAtUtc;
        return new IssuedToken(token, expiresAt);
    }
}