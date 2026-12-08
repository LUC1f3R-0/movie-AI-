namespace movie_AI_BE.Options;

public class AuthCookieOption
{
    public const string SectionName = "AuthCookies";

    public string AccessTokenName { get; set; } = "access_token";
    public string RefreshTokenName { get; set; } = "refresh_token";

    public string AccessTokenPath { get; set; } = "/";
    public string RefreshTokenPath { get; set; } = "/api/auth/refresh";

    public bool HttpOnly { get; set; } = true;
    public bool Secure { get; set; } = true;
    public SameSiteMode SameSite { get; set; } = SameSiteMode.None;

    public string? Domain { get; set; }
}