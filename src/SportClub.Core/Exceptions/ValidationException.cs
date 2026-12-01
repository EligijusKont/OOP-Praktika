namespace SportClub.Core.Exceptions;

public class ValidationException : SportClubException
{
    public ValidationException(string message) : base(message)
    {
    }
}