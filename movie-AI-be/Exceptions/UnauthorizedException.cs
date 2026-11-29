using System.Net;

namespace movie_AI_BE.Exceptions;

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message):base(message, HttpStatusCode.Unauthorized)
    { }
}