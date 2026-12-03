namespace SportClub.Core.Interfaces;

public interface IClock
{
    DateTime Now { get; }
    DateOnly Today { get; }
}