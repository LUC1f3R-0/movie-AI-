
namespace movie_AI_BE.Repository.Interface;

public interface IAuthRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct);
}