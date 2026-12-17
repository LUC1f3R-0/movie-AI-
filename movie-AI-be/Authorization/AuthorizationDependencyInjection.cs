using movie_AI_BE.Enums;

namespace movie_AI_BE.Authorization;

public static class AuthorizationDependencyInjection
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
            {
                services.AddAuthorizationBuilder();
                
                options.AddPolicy(AuthorizationPolicies.AdminOnly,
                    policy => policy.RequireRole(nameof(RoleType.Admin)));

                options.AddPolicy(AuthorizationPolicies.MemberOnly,
                    policy => policy.RequireRole(nameof(RoleType.Member)));

                options.AddPolicy(AuthorizationPolicies.AuthenticatedUser,
                    policy => policy.RequireAuthenticatedUser());
            });
        return services;
    }
}
