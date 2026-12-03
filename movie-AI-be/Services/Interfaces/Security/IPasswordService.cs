namespace movie_AI_BE.Security.Interface;

public interface IPasswordService
{
    string Hash(string password);

    bool Verify(string password, string passwordHashed);
}