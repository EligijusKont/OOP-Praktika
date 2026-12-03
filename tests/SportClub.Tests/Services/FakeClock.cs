using SportClub.Core.Interfaces;

namespace SportClub.Tests.Services;

public class FakeClock : IClock
{
    public DateTime Now { get; set; } = new(2026, 12, 1, 10, 0, 0);
    public DateOnly Today => DateOnly.FromDateTime(Now);

    public void AddDays(int days) => Now = Now.AddDays(days);
}
