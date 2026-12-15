using System.Net;

namespace movie_AI_BE.Exceptions;

public abstract class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string Code { get; }

    protected AppException(string message, HttpStatusCode statusCode, string code) : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }
}