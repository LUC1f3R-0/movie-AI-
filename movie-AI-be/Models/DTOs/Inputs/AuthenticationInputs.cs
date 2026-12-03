using System.ComponentModel.DataAnnotations;

namespace movie_AI_BE.AuthenticationInputs;

public sealed record LoginInput(
    [Required]
    [EmailAddress]
    string Email,

    [Required]
    string Password
);

public sealed record RegisterInput(

    string? Name,

    [Required]
    string Passowrd,

    [Required]
    [EmailAddress]
    string Email,

    [Required]
    string ConfirmPassowrd
);