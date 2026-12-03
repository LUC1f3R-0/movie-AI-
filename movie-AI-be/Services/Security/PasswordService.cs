using Microsoft.AspNetCore.Identity;
using movie_AI_BE.Security.Interface;

namespace movie_AI_BE.Security.Services;

public sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _hasher = new();
    
    public string Hash(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verify(string password, string passwordHashed)
    {
        var result = _hasher.VerifyHashedPassword(null!, passwordHashed, password);

        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}