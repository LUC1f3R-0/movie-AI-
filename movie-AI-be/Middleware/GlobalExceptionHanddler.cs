using Microsoft.AspNetCore.Diagnostics;
using movie_AI_BE.Models.Responces;

namespace movie_AI_BE.Exceptions;

public sealed class GlobalExceptionHanddler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHanddler> _logger;

    public GlobalExceptionHanddler(ILogger<GlobalExceptionHanddler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "An unhandled exception occurred.");

        int statusCode;
        string message;
        string? code = null;

        if (exception is AppException appException)
        {
            statusCode = (int)appException.StatusCode;
            message = appException.Message;
            code = appException.Code;
        }
        else
        {
            statusCode = StatusCodes.Status500InternalServerError;
            message = "An unexpected server error occurred.";
        }

        var response = new ApiResponses<object>
        {
            Success = false,
            Message = message,
            Code = code,
            Data = null
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}