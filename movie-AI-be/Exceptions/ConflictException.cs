using System.Net;
namespace movie_AI_BE.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string messege, string code) : base(messege, HttpStatusCode.Conflict, code)
    { }
}