using movie_AI_BE.Entities;

namespace movie_AI_BE.Repository.Interface;

public interface IContentRepository
{
    Task<Content> CreateContent(Content content, List<int> existingGenreIds, List<string> newGenres, CancellationToken ct = default);
}