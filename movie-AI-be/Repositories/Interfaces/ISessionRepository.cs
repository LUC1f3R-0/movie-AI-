using movie_AI_BE.Entities;

namespace movie_AI_BE.Repository.Interface;

public interface ISessionRepository
{
    Task<Session> AddSessionAsync(Session session, CancellationToken ct = default);
}