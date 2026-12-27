namespace movie_AI_BE.Service.Interface;

public interface IPosterStorageService
{
    Task<string> SavePosterAsync(IFormFile poster, CancellationToken ct);

    Task DeletePosterAsync(string relativePath, CancellationToken ct);
}