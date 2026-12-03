using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class StatisticsService
{
    private readonly IStatisticsRepository _statistics;
    private readonly IPaymentRepository _payments;
    private readonly IClock _clock;

    public StatisticsService(IStatisticsRepository statistics, IPaymentRepository payments, IClock clock)
    {
        _statistics = statistics;
        _payments = payments;
        _clock = clock;
    }

    public int GetRevenueCents(DateOnly from, DateOnly to) =>
        _payments.GetTotalBetween(from.ToDateTime(TimeOnly.MinValue), to.AddDays(1).ToDateTime(TimeOnly.MinValue));

    public int GetActiveMemberCount() => _statistics.GetActiveMemberCount(_clock.Today);

    public IReadOnlyList<PopularityItem> GetPopularPlans(int top) => _statistics.GetPopularPlans(top);

    public IReadOnlyList<PopularityItem> GetPopularSessions(int top) => _statistics.GetPopularSessions(top);
}