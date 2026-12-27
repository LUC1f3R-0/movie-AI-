namespace movie_AI_BE.Entities;

public sealed class Genre
{
    public int Id { get; set; }
    public Guid GenreUuid { get; set; }
    public string GenreName { get; set; } = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<ContentGenre> ContentGenres { get; set; } = new List<ContentGenre>();
}