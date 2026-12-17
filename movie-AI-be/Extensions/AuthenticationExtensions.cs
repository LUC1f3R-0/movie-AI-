using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using movie_AI_BE.Enums;
using movie_AI_BE.Options;
using movie_AI_BE.Exceptions;
using movie_AI_BE.Models.Responces;

namespace movie_AI_BE.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("JWT configuration is missing.");

        var cookieOptions = configuration.GetSection(AuthCookieOption.SectionName).Get<AuthCookieOption>() ?? new AuthCookieOption();

        if (string.IsNullOrWhiteSpace(jwt.Issure) ||string.IsNullOrWhiteSpace(jwt.Audience) ||string.IsNullOrWhiteSpace(jwt.SecretKey) ||Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32 ||jwt.AccessTokenExpirationMinute <= 0 ||jwt.RefreshTokenExpirationDays <= 0)
        {
            throw new InvalidOperationException("JWT configuration is missing or invalid.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issure,

                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),

                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,

                    ValidAlgorithms = new[]
                    {
                        SecurityAlgorithms.HmacSha256
                    },

                    ClockSkew = TimeSpan.Zero,

                    NameClaimType = "sub",
                    RoleClaimType = "role"
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (context.Request.Cookies.TryGetValue(cookieOptions.AccessTokenName,out var token) &&!string.IsNullOrWhiteSpace(token))
                        {
                            context.Token = token;
                        }
                        else
                        {
                            context.NoResult();
                        }

                        return Task.CompletedTask;
                    },

                    OnTokenValidated = context =>
                    {
                        var claims = context.Principal;

                        var sub = claims?.FindFirst("sub")?.Value;
                        var role = claims?.FindFirst("role")?.Value;
                        var email = claims?.FindFirst("email")?.Value;
                        var status = claims?.FindFirst("status")?.Value;
                        var sid = claims?.FindFirst("sid")?.Value;
                        var jti = claims?.FindFirst("jti")?.Value;

                        if (!Guid.TryParse(sub, out var userUuid) ||userUuid == Guid.Empty ||!Guid.TryParse(sid, out var sessionUuid) ||sessionUuid == Guid.Empty ||!Guid.TryParse(jti, out var tokenUuid) ||tokenUuid == Guid.Empty ||string.IsNullOrWhiteSpace(email) ||!Enum.TryParse<RoleType>(role, out _) ||!Enum.TryParse<StatusTypes>(status, out _))
                        {
                            context.Fail("Invalid token claims.");
                        }

                        return Task.CompletedTask;
                    },

                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        if (context.Response.HasStarted)
                            return;

                        var hasAccessToken = context.Request.Cookies.TryGetValue(cookieOptions.AccessTokenName, out var token) && !string.IsNullOrWhiteSpace(token);

                        var isExpired = context.AuthenticateFailure is SecurityTokenExpiredException;

                        var code = isExpired ? AuthErrorCodes.AccessTokenExpired : hasAccessToken ? AuthErrorCodes.AccessTokenInvalid : AuthErrorCodes.AccessTokenMissing;

                        var message = code switch
                        {
                            AuthErrorCodes.AccessTokenExpired =>"Access token has expired.",

                            AuthErrorCodes.AccessTokenMissing => "Access token is missing.",

                            _ => "Access token is invalid."
                        };

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsJsonAsync(new ApiResponses<object>
                            {
                                Success = false,
                                Message = message,
                                Code = code,
                                Data = null
                            }
                        );
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}