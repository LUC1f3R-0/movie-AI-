
using movie_AI_BE.Entities;

namespace movie_AI_BE.Repository.Interface;

public interface IAuthRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);

    Task<User> AddUserAsync(User user, CancellationToken ct = default);

    Task<User?> GetUserByEmailAsync(string email, CancellationToken ct = default);

    Task<User?> GetUserById(int userId, CancellationToken ct = default);

    Task<User?> GetUserByUuidAsync(Guid useruuid, CancellationToken ct = default);
}