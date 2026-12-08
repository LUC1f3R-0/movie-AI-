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
}