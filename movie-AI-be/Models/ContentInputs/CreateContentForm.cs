namespace movie_AI_BE.ContentInputs;

public sealed class CreateContentForm
{
    public string Content { get; set; } = string.Empty;

    public IFormFile? Poster { get; set; }
}