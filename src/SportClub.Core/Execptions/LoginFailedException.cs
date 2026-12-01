namespace SportClub.Core.Exceptions;

public abstract class LoginFailedException : Exception
{
    protected LoginFailedException(string message) : base(message)
    {
    }
}