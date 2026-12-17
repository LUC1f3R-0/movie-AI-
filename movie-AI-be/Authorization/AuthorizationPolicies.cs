namespace movie_AI_BE.Authorization;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string MemberOnly = "MemberOnly";
    public const string AuthenticatedUser = "AuthenticatedUser";
}