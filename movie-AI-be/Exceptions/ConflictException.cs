using System.Net;
namespace movie_AI_BE.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string messege) : base(messege, HttpStatusCode.Conflict)
    { }
}