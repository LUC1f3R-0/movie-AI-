namespace movie_AI_BE.Exceptions;

public static class AuthErrorCodes
{
    public const string AccessTokenMissing = "ACCESS_TOKEN_MISSING";
    public const string AccessTokenExpired = "ACCESS_TOKEN_EXPIRED";
    public const string AccessTokenInvalid = "ACCESS_TOKEN_INVALID";

    public const string RefreshTokenMissing = "REFRESH_TOKEN_MISSING";
    public const string RefreshTokenInvalid = "REFRESH_TOKEN_INVALID";
    public const string RefreshTokenExpired = "REFRESH_TOKEN_EXPIRED";
}


public static class AppErrorCodes
{
    // Authentication
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string AccessTokenMissing = "ACCESS_TOKEN_MISSING";
    public const string AccessTokenExpired = "ACCESS_TOKEN_EXPIRED";
    public const string AccessTokenInvalid = "ACCESS_TOKEN_INVALID";
    public const string RefreshTokenMissing = "REFRESH_TOKEN_MISSING";
    public const string RefreshTokenInvalid = "REFRESH_TOKEN_INVALID";
    public const string RefreshTokenExpired = "REFRESH_TOKEN_EXPIRED";
    public const string InvalidSession = "INVALID_SESSION";

    // Validation
    public const string PasswordMismatch = "PASSWORD_MISMATCH";
    public const string InvalidEmail = "INVALID_EMAIL";
    public const string InvalidPassword = "INVALID_PASSWORD";

    // Conflict
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";

    // Not Found
    public const string UserNotFound = "USER_NOT_FOUND";
}