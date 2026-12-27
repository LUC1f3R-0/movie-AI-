using movie_AI_BE.Enums;

namespace movie_AI_BE.Entities;

public sealed class Content
{
    public int Id { get; set; }
    public Guid ContentUuid { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public ContentType Type { get; set; }
    public string? Poster { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? YoutubeLink { get; set; }
    public bool Status { get; set; } = false;
    public bool IsMembersOnly { get; set; } = false;

    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<ContentGenre> ContentGenres { get; set; } = new List<ContentGenre>();
}