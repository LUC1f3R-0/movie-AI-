using System.Net;

namespace movie_AI_BE.Exceptions;

public class ValidationException : AppException
{
    public ValidationException(string messege, string codee) : base(messege, HttpStatusCode.BadRequest, codee)
    { }
}