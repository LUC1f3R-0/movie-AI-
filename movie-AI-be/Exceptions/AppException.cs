using System.Net;

namespace movie_AI_BE.Exceptions;

public abstract class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }
    
    public AppException(string messege, HttpStatusCode statusCode):base(messege)
    {
        StatusCode = statusCode;
    }
}
