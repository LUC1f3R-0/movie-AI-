using movie_AI_BE.ContentInputs;
using movie_AI_BE.Models.Responses;

namespace movie_AI_BE.Service.Interface;

public interface IContentService
{
    Task<ContentDto> CreateContentAsync(CreateContentInput request, IFormFile? poster, CancellationToken ct);
}