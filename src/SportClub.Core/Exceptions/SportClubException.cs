namespace SportClub.Core.Exceptions;

public abstract class SportClubException : Exception
{
    protected SportClubException(string message) : base(message)
    {
    }
}
