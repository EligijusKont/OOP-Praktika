using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteStatisticsRepository : IStatisticsRepository
{
    private readonly SqliteSession _session;

    public SqliteStatisticsRepository(SqliteSession session)
    {
        _session = session;
    }

    public int GetActiveMemberCount(DateOnly date)
    {
        using var command = _session.CreateCommand("""
            SELECT COUNT(DISTINCT MemberId) FROM Memberships
            WHERE StartDate <= @date AND EndDate >= @date AND (VisitsLeft IS NULL OR VisitsLeft > 0);
            """, ("@date", date));
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public IReadOnlyList<PopularityItem> GetPopularPlans(int top) =>
        QueryItems("""
                   SELECT p.Name AS Name, COUNT(pay.Id) AS Count
                   FROM MembershipPlans p
                   JOIN Memberships m ON m.PlanId = p.Id
                   JOIN Payments pay ON pay.MembershipId = m.Id
                   GROUP BY p.Id, p.Name
                   ORDER BY Count DESC
                   LIMIT @top;
                   """, top);

    public IReadOnlyList<PopularityItem> GetPopularSessions(int top) =>
        QueryItems("""
                   SELECT s.Title AS Name, COUNT(b.Id) AS Count
                   FROM TrainingSessions s
                   JOIN Bookings b ON b.TrainingSessionId = s.Id AND b.IsCancelled = 0
                   GROUP BY s.Title
                   ORDER BY Count DESC
                   LIMIT @top;
                   """, top);

    private IReadOnlyList<PopularityItem> QueryItems(string sql, int top)
    {
        using var command = _session.CreateCommand(sql, ("@top", top));
        using var reader = command.ExecuteReader();
        var items = new List<PopularityItem>();
        while (reader.Read())
            items.Add(new PopularityItem(reader.ReadText("Name"), reader.ReadInt("Count")));
        return items;
    }
}
