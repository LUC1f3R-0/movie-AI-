using System.Security.Cryptography;
using System.Text;
using movie_AI_BE.AuthenticationInputs;
using movie_AI_BE.AuthenticationResponses;
using movie_AI_BE.Entities;
using movie_AI_BE.Exceptions;
using movie_AI_BE.Models.DTOs.Responses;
using movie_AI_BE.Repository.Interface;
using movie_AI_BE.Security.Interface;
using movie_AI_BE.Service.Interface;

namespace movie_AI_BE.Services;

public sealed class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly ISessionRepository _sessionRepository;
    
    public AuthService(IAuthRepository authRepository, IPasswordService passwordService, ITokenService tokenService, ISessionRepository sessionRepository)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _sessionRepository = sessionRepository;
    }

    public async Task<UserDto> RegisterAsync(RegisterInput input, CancellationToken ct = default)
    {
        if (input.Passowrd != input.ConfirmPassowrd)
        {
            throw new ValidationException("Passwords do not match.", AppErrorCodes.PasswordMismatch);
        }
        var emailExists = await _authRepository.ExistsByEmailAsync(input.Email, ct);

        if (emailExists)
        {
            throw new ConflictException("Email already exists.", AppErrorCodes.EmailAlreadyExists);
        }
        var hashedPassword = _passwordService.Hash(input.Passowrd);
        
        var user = new User
        {
            Name = input.Name ?? string.Empty,
            Email = input.Email,
            Hashed_Password = hashedPassword
        };
        var createdUser = await _authRepository.AddUserAsync(user, ct);
        return ConvertTo(createdUser);
    }

    public async Task<LoginResponse> LoginAsync(LoginInput input, CancellationToken ct   = default)
    {
        var user = await _authRepository.GetUserByEmailAsync(input.Email, ct);
        if (user is null || !_passwordService.Verify(input.Password, user.Hashed_Password))
        {
            throw new UnauthorizedException("Invalid email or password.", AppErrorCodes.InvalidCredentials);
        }
        var refreshSecret = _tokenService.GenerateRefreshToken();
        var refreshTokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshSecret.Value)));

        var now = DateTimeOffset.UtcNow;

        var session = new Session
        {
            UserId = user.Id,
            RefreshTokenHash = refreshTokenHash,

            IpAddress = input.IpAddress,
            DeviceId = input.DeviceId,
            DeviceName = input.DeviceName,

            Created_atutc = now,
            Updated_atutc = now,
            Expired_atutc = refreshSecret.ExpiresAtUtc
        };

        await _sessionRepository.AddSessionAsync(session, ct);
        var accessToken = _tokenService.GenerateAccessToken(user, session.SessionUuid);

        return new LoginResponse
        (
            user.UserUuid,
            user.Name,
            user.Email,
            user.Role,
            user.Status,
            user.IsVerified,

            accessToken.Value,
            refreshSecret.Value,

            accessToken.ExpiresAtUtc,
            refreshSecret.ExpiresAtUtc
        );
    }

    public async Task<UserDto> GetCurrentUserAsync(string? userUuid, CancellationToken ct = default)
    {
        
        if (string.IsNullOrWhiteSpace(userUuid))
        {
            throw new UnauthorizedException("User identity is missing.", AppErrorCodes.AccessTokenInvalid);
        }
    
        if (!Guid.TryParse(userUuid, out var guidUuid))
        {
            throw new UnauthorizedException("Invalid user identity.", AppErrorCodes.AccessTokenInvalid);
        }
    
        var user = await _authRepository.GetUserByUuidAsync(guidUuid, ct);
    
        if (user is null)
        {
            throw new UnauthorizedException("The authenticated user could not be found.", AppErrorCodes.AccessTokenInvalid);
        }
    
        return ConvertTo(user);
    }
    
    private static UserDto ConvertTo(User user)
    {
        return new UserDto
        (
            user.UserUuid,
            user.Name,
            user.Email,
            user.Role,
            user.Status,
            user.IsVerified
        );
    }
}