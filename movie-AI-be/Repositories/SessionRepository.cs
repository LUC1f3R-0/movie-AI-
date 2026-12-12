using Microsoft.EntityFrameworkCore;
using movie_AI_BE.Entities;
using movie_AI_BE.Persistence;
using movie_AI_BE.Repository.Interface;

namespace movie_AI_BE.Repository;

public sealed class SessionRepository : ISessionRepository
{
    private readonly AppDbContext _context;
    
    public SessionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Session> AddSessionAsync(Session session, CancellationToken ct = default)
    {
        await _context.AddAsync(session, ct);
        await _context.SaveChangesAsync(ct);

        return session;
    }

    public async Task<Session?> GetSessionByHashAsync(string token, CancellationToken ct = default)
    {
        return await _context.Sessions.FirstOrDefaultAsync(s => s.RefreshTokenHash == token, ct);
    }

    public async Task UpdateSessionAsync(Session session, CancellationToken ct = default)
    {
        _context.Sessions.Update(session);
        await _context.SaveChangesAsync(ct);
    }
}