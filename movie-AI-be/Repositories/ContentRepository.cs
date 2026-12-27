using Microsoft.EntityFrameworkCore;
using movie_AI_BE.Entities;
using movie_AI_BE.Persistence;
using movie_AI_BE.Repository.Interface;

namespace movie_AI_BE.Repository;

public sealed class ContentRepository : IContentRepository
{
    private readonly AppDbContext _context;

    public ContentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Content> CreateContent(Content content, List<int> existingGenreIds, List<string> newGenres, CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        var genres = await _context.Genres.Where(g => existingGenreIds.Contains(g.Id)).ToListAsync(ct);

        if (genres.Count != existingGenreIds.Distinct().Count())
        {
            throw new InvalidOperationException("One or more selected genres do not exist.");
        }

        var normalizedNewGenres = newGenres.Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => g.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        var normalizedNames = normalizedNewGenres.Select(g => g.ToLowerInvariant()).ToList();

        var matchingGenres = await _context.Genres.Where(g => normalizedNames.Contains(g.GenreName.ToLower())).ToListAsync(ct);

        var existingNames = matchingGenres.Select(g => g.GenreName).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var genresToInsert = normalizedNewGenres.Where(g => !existingNames.Contains(g)).Select(g => new Genre
        {
            GenreName = g
        }).ToList();

        await _context.Genres.AddRangeAsync(genresToInsert, ct);
        
        genres.AddRange(matchingGenres);
        genres.AddRange(genresToInsert);

        await _context.Contents.AddAsync(content, ct);

        await _context.SaveChangesAsync(ct);

        var contentGenres = genres.DistinctBy(g => g.Id).Select(g => new ContentGenre
        {
            ContentId = content.Id,
            GenreId = g.Id
        }).ToList();

        await _context.ContentGenres.AddRangeAsync(contentGenres, ct);

        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        return content;
    }
    
}