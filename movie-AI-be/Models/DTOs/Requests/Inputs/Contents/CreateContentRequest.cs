using System.ComponentModel.DataAnnotations;
using movie_AI_BE.Enums;

namespace movie_AI_BE.ContentInputs;

public sealed record CreateContentInput(
    [Required]
    [MaxLength(200)]
    string Title,

    [Required]
    string Description,

    [Range(1888, 2100)]
    int Year,

    ContentType ContentType,

    bool IsMembersOnly,

    string? YoutubeLink,

    [Required]
    List<int> ExistingGenreIds,

    [Required]
    List<string> NewGenres
);