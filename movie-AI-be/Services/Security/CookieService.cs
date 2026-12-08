
using movie_AI_BE.AuthenticationResponses;
using movie_AI_BE.Options;
using movie_AI_BE.Security.Interface;

namespace movie_AI_BE.Security.Services;

public sealed class CookieService : ICookieService
{
    private readonly AuthCookieOption _options;

    public CookieService(IConfiguration configuration)
    {
        _options = configuration.GetSection(AuthCookieOption.SectionName).Get<AuthCookieOption>() ?? throw new InvalidOperationException("Cookie configuration is missing");
    }

    public  void SetAuthCookie(HttpResponse response, string accessToken, DateTimeOffset accessTokenExpires_at, string refreshToken, DateTimeOffset refreshTokenExpired_at)
    {
        var accessCookieOptions = new CookieOptions
        {
            HttpOnly = _options.HttpOnly,
            Secure = _options.Secure,
            SameSite = _options.SameSite,
            Path = _options.AccessTokenPath,
            Domain = _options.Domain,
            Expires = accessTokenExpires_at
        };

        var refreshCookieOptions = new CookieOptions
        {
            HttpOnly = _options.HttpOnly,
            Secure = _options.Secure,
            SameSite = _options.SameSite,
            Path = _options.RefreshTokenPath,
            Domain = _options.Domain,
            Expires = refreshTokenExpired_at
        };

        response.Cookies.Append(_options.AccessTokenName, accessToken, refreshCookieOptions);
        response.Cookies.Append(_options.RefreshTokenName, refreshToken, accessCookieOptions);        
    }
}