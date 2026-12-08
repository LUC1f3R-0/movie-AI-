namespace movie_AI_BE.Security.Interface;

public interface ICookieService
{
    void SetAuthCookie(HttpResponse response, string accessToken, DateTimeOffset accessTokenExpires_at, string refreshSecret, DateTimeOffset refreshTokenExpired_at);

    // void ClearAuthCookie(HttpResponse response);
}