using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class SystemClock : IClock
{
    public DateTime Now => DateTime.Now;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
}