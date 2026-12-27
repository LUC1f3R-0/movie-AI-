using movie_AI_BE.Enums;

namespace movie_AI_BE.Models.Responses;

public sealed record ContentDto(
    Guid Uuid,
    string Title,
    int Year,
    ContentType ContentType,
    string? Poster,
    string Description,
    string? YoutubeLink,
    bool Status,
    bool IsMembersOnly,
    string[] Genres
);