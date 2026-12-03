namespace SportClub.Core.Interfaces;

public interface IStatisticsRepository
{
    int GetActiveMemberCount(DateOnly date);
    IReadOnlyList<PopularityItem> GetPopularPlans(int top);
    IReadOnlyList<PopularityItem> GetPopularSessions(int top);
}