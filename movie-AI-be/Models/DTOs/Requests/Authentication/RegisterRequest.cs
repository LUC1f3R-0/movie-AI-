using System.ComponentModel.DataAnnotations;

namespace movie_AI_BE.AuthenticationResponses;

public sealed class RegisterRequest
{
    public string? Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is Required")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is Required")]
    public string ConfirmPassword { get; set; } = string.Empty;
}