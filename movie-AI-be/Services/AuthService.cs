using movie_AI_BE.AuthenticationInputs;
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
    
    public AuthService(IAuthRepository authRepository, IPasswordService passwordService, ITokenService tokenService)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<UserDto> RegisterAsync(RegisterInput input, CancellationToken ct = default)
    {
        if (input.Passowrd != input.ConfirmPassowrd)
        {
            throw new ValidationException("Passwords do not match.");
        }
        var emailExists = await _authRepository.ExistsByEmailAsync(input.Email, ct);

        if (emailExists)
        {
            throw new ConflictException("Email already exists.");
        }
        var hashedPassword = _passwordService.Hash(input.Passowrd);
        Console.WriteLine(hashedPassword);
        var user = new User
        {
            Name = input.Name ?? string.Empty,
            Email = input.Email,
            Hashed_Password = hashedPassword
        };
        var createdUser = await _authRepository.AddUserAsync(user, ct);
        return Convert(createdUser);
    }

    public async Task<UserDto> LoginAsync(LoginInput input, CancellationToken ct=default)
    {
        var user = await _authRepository.GetUserByEmailAsync(input.Email, ct);

        if (user is null || _passwordService.Verify(input.Password, user.Hashed_Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }
        // var bhigbe = _tokenService.GenerateAccessToken(user);
        return Convert(user);
    }
    
    private static UserDto Convert(User user)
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