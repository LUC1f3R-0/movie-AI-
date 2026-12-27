using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using movie_AI_BE.Authorization;
using movie_AI_BE.ContentInputs;
using movie_AI_BE.Models.Responces;
using movie_AI_BE.Models.Responses;
using movie_AI_BE.Service.Interface;

namespace movie_AI_BE.Controller;

[ApiController]
[Route("api/contents")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
public sealed class ContentController : ControllerBase
{
    private readonly IContentService _contentService;
    
    public ContentController(IContentService contentService)
    {
        _contentService = contentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetContent(CancellationToken ct)
    {
        Console.WriteLine("Getting corking");
        return Ok();
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponses<ContentDto>>> CreateContent([FromForm] CreateContentForm form, CancellationToken ct)
    {
        // Deserialize JSON content
        CreateContentInput? request;
    
        try
        {
            request = JsonSerializer.Deserialize<CreateContentInput>(form.Content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
            );
        }
        catch (JsonException)
        {
            return BadRequest(new ApiResponses<ContentDto>
            {
                Success = false,
                Message = "Invalid content data."
            });
        }
    
        if (request is null)
        {
            return BadRequest(new ApiResponses<ContentDto>
            {
                Success = false,
                Message = "Content data is required."
            });
        }
    
        // Validate the deserialized DTO
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, validateAllProperties: true);
    
        if (!isValid)
        {
            foreach (var error in validationResults)
            {
                ModelState.AddModelError(error.MemberNames.FirstOrDefault() ?? string.Empty, error.ErrorMessage ?? "Invalid value.");
            }
            return ValidationProblem(ModelState);
        }
    
        // Normalize inputs
        var inputs = request with
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            YoutubeLink = string.IsNullOrWhiteSpace(request.YoutubeLink)? null: request.YoutubeLink.Trim()
        };

        // Pass content and image to service
        var result = await _contentService.CreateContentAsync(inputs, form.Poster, ct);

        return StatusCode(StatusCodes.Status201Created, new ApiResponses<ContentDto>
        {
            Success = true,
            Message = $"{result.Title} created successfully",
            Data = result
        });
    }
}