using movie_AI_BE.AuthenticationResponses;

namespace movie_AI_BE.Services.Interface;

public interface ITokenRefreshService
{
    Task<RefrehedTokenResponse> RefreshToken(string token, CancellationToken ct);    
}