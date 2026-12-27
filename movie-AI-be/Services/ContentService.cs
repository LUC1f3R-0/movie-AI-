using movie_AI_BE.ContentInputs;
using movie_AI_BE.Entities;
using movie_AI_BE.Models.Responses;
using movie_AI_BE.Repository.Interface;
using movie_AI_BE.Service.Interface;

namespace movie_AI_BE.Services;

public sealed class ContentService : IContentService
{
    private readonly IContentRepository _repository;
    private readonly IPosterStorageService _posterStorage;
    private readonly ILogger<ContentService> _logger;

    public ContentService(IContentRepository repository, IPosterStorageService posterStorage, ILogger<ContentService> logger)
    {
        _repository = repository;
        _posterStorage = posterStorage;
        _logger = logger;
    }

    public async Task<ContentDto> CreateContentAsync(CreateContentInput request, IFormFile? poster, CancellationToken ct)
    {
        string? posterPath = null;

        try
        {
            // 1. Save poster image
            if (poster is not null)
            {
                posterPath = await _posterStorage.SavePosterAsync(poster, ct);
            }

            // 2. Create content entity
            var content = new Content
            {
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Year = request.Year,
                Type = request.ContentType,
                IsMembersOnly = request.IsMembersOnly,
                YoutubeLink = request.YoutubeLink?.Trim(),
                Poster = posterPath
            };

            // 3. Save content and genres through repository
            var result = await _repository.CreateContent(
                content,
                request.ExistingGenreIds,
                request.NewGenres,
                ct
            );

            // 4. Return DTO
            return new ContentDto(
                result.ContentUuid,
                result.Title,
                result.Year,
                result.Type,
                result.Poster,
                result.Description,
                result.YoutubeLink,
                result.Status,
                result.IsMembersOnly,
                result.ContentGenres
                    .Select(cg => cg.Genre.GenreName)
                    .ToArray()
            );
        }
        catch
        {
            // Remove uploaded image if content creation fails
            if (posterPath is not null)
            {
                try
                {
                    await _posterStorage.DeletePosterAsync(posterPath, CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogError(cleanupException, "Failed to clean up poster {PosterPath}", posterPath);
                }
            }

            throw;
        }
    }
}