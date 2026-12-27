using movie_AI_BE.Service.Interface;

namespace movie_AI_BE.Services;

public sealed class LocalPosterStorageService : IPosterStorageService
{
    private readonly IWebHostEnvironment _environment;

    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    
    public LocalPosterStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> SavePosterAsync(IFormFile poster,CancellationToken ct)
    {
        if (poster.Length == 0) throw new InvalidOperationException("Poster image is empty.");

        if (poster.Length > MaxFileSize) throw new InvalidOperationException("Poster image exceeds the 5 MB limit.");
        
        var extension = Path.GetExtension(poster.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension)) throw new InvalidOperationException("Unsupported poster image format.");
        
        // Verify the actual file signature
        await using (var input = poster.OpenReadStream())
        {
            var header = new byte[12];
            var bytesRead = await input.ReadAsync(header.AsMemory(), ct);

            if (!HasValidSignature(header, bytesRead, extension)) throw new InvalidOperationException("Invalid image file.");
        }

        var directory = GetPosterDirectory();

        Directory.CreateDirectory(directory);

        // Generate a unique server-side filename
        var fileName = $"{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{extension}";

        var fullPath = Path.Combine(directory, fileName);

        try
        {
            await using var output = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true
            );

            await poster.CopyToAsync(output, ct);
        }
        catch
        {
            if (File.Exists(fullPath))
                File.Delete(fullPath);

            throw;
        }

        // Return the relative path to store in PostgreSQL
        return $"/uploads/posters/{fileName}";
    }

    public Task DeletePosterAsync(string relativePath, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        // Only allow deleting files from the poster directory
        var fileName = Path.GetFileName(relativePath);
        var fullPath = Path.Combine(GetPosterDirectory(), fileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private string GetPosterDirectory()
    {
        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        
        return Path.Combine(webRoot, "uploads", "posters");
    }

    private static bool HasValidSignature(
        byte[] header,
        int length,
        string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" =>
                length >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                length >= 8 &&
                header.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),

            ".webp" =>
                length >= 12 &&
                System.Text.Encoding.ASCII.GetString(header, 0, 4) == "RIFF" &&
                System.Text.Encoding.ASCII.GetString(header, 8, 4) == "WEBP",

            _ => false
        };
    }
}