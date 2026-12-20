using movie_AI_BE.Enums;

namespace movie_AI_BE.Authorization;

public static class AuthorizationDependencyInjection
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()

        .AddPolicy(AuthorizationPolicies.AdminOnly,
            policy => policy.RequireAuthenticatedUser().RequireRole(nameof(RoleType.Admin)))

        .AddPolicy(AuthorizationPolicies.MemberOnly,
            policy => policy.RequireAuthenticatedUser().RequireRole(nameof(RoleType.Member)))

        .AddPolicy(AuthorizationPolicies.AuthenticatedUser,
            policy => policy.RequireAuthenticatedUser());

        return services;
    }
}
