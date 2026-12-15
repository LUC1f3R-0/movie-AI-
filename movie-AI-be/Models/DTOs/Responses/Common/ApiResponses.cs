
namespace movie_AI_BE.Models.Responces;

public class ApiResponses<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Code { get; set; } = string.Empty;
    public T? Data { get; init; }
}