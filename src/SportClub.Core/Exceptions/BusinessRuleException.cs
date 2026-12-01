namespace SportClub.Core.Exceptions;

public class BusinessRuleException : SportClubException
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}