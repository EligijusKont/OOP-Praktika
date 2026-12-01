namespace SportClub.Core.Exceptions;

public class NotFoundException : SportClubException
{
    public NotFoundException(string message) : base(message)
    {
    }
}