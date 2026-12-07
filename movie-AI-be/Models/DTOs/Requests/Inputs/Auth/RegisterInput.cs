
using System.ComponentModel.DataAnnotations;

namespace movie_AI_BE.AuthenticationInputs;

public sealed record RegisterInput(

    string? Name,

    [Required]
    [EmailAddress]
    string Email,

    [Required]
    string Passowrd,

    [Required]
    string ConfirmPassowrd
);