using movie_AI_BE.AuthenticationInputs;
using movie_AI_BE.AuthenticationResponses;
using movie_AI_BE.Models.DTOs.Responses;

namespace movie_AI_BE.Service.Interface;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterInput input, CancellationToken ct = default);

    Task<LoginResponse> LoginAsync(LoginInput input, CancellationToken ct = default);

    Task<UserDto> GetCurrentUserAsync(string? userUuid, CancellationToken ct = default);  
}