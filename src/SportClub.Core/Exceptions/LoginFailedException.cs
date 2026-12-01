namespace SportClub.Core.Exceptions;

public class LoginFailedException : SportClubException
{
    public LoginFailedException(string message) : base(message)
    {
    }
}