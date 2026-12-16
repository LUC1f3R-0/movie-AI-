using Microsoft.EntityFrameworkCore;
using movie_AI_BE.Entities;
using movie_AI_BE.Persistence;
using movie_AI_BE.Repository.Interface;

namespace movie_AI_BE.Repository;

public sealed class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
    {

        return await _context.Users.AnyAsync(u => u.Email == email, ct);
    }

    public async Task<User> AddUserAsync(User user, CancellationToken ct = default)
    {
        await _context.Users.AddAsync(user, ct);
        await _context.SaveChangesAsync(ct);

        return user;
    }

    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public async Task<User?> GetUserById(int userId, CancellationToken ct = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
    }

    public async Task<User?> GetUserByUuidAsync(Guid useruuid, CancellationToken ct = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserUuid == useruuid, ct);
    }
}