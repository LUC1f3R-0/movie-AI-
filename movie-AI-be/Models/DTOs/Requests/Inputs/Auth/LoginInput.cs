
using System.ComponentModel.DataAnnotations;

namespace movie_AI_BE.AuthenticationInputs;

public sealed record LoginInput(
    [Required]
    [EmailAddress]
    string Email,

    [Required]
    string Password,

    string? IpAddress,

    string? DeviceId,

    string? DeviceName
);