using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteMembershipRepository : SqliteRepository<Membership>, IMembershipRepository
{
    private const string SelectWithPlanType = """
        SELECT m.*, p.Type AS PlanType
        FROM Memberships m
        JOIN MembershipPlans p ON p.Id = m.PlanId
        """;

    private readonly SqliteSuspensionRepository _suspensions;

    public SqliteMembershipRepository(SqliteSession session) : base(session)
    {
        _suspensions = new SqliteSuspensionRepository(session);
    }

    public Membership? GetById(int id) => QuerySingle($"{SelectWithPlanType} WHERE m.Id = @id;", ("@id", id));

    public IReadOnlyList<Membership> GetAll() => Query($"{SelectWithPlanType} ORDER BY m.StartDate DESC;");

    public Membership? GetLatestForMember(int memberId) =>
        QuerySingle($"{SelectWithPlanType} WHERE m.MemberId = @member ORDER BY m.StartDate DESC, m.Id DESC LIMIT 1;",
            ("@member", memberId));

    public IReadOnlyList<Membership> GetForMember(int memberId) =>
        Query($"{SelectWithPlanType} WHERE m.MemberId = @member ORDER BY m.StartDate DESC, m.Id DESC;",
            ("@member", memberId));

    public IReadOnlyList<Membership> GetExpiringBetween(DateOnly from, DateOnly to) =>
        Query($"{SelectWithPlanType} WHERE m.EndDate BETWEEN @from AND @to ORDER BY m.EndDate;",
            ("@from", from), ("@to", to));

    public int Add(Membership membership) =>
        Insert(membership, """
                           INSERT INTO Memberships (MemberId, PlanId, StartDate, EndDate, VisitsLeft)
                           VALUES (@member, @plan, @start, @end, @visits);
                           """,
            ("@member", membership.MemberId), ("@plan", membership.PlanId), ("@start", membership.StartDate),
            ("@end", membership.EndDate), ("@visits", VisitsLeftOf(membership)));

    public void Update(Membership membership) =>
        Execute("UPDATE Memberships SET EndDate = @end, VisitsLeft = @visits WHERE Id = @id;",
            ("@end", membership.EndDate), ("@visits", VisitsLeftOf(membership)), ("@id", membership.Id));

    protected override Membership Map(SqliteDataReader reader)
    {
        var id = reader.ReadInt("Id");
        var memberId = reader.ReadInt("MemberId");
        var planId = reader.ReadInt("PlanId");
        var startDate = reader.ReadDate("StartDate");
        var endDate = reader.ReadDate("EndDate");
        var suspensions = _suspensions.GetForMembership(id);

        Membership membership = reader.ReadEnum<PlanType>("PlanType") switch
        {
            PlanType.VisitBased => new VisitBasedMembership(memberId, planId, startDate, endDate,
                reader.ReadInt("VisitsLeft"), suspensions),
            _ => new TimeBasedMembership(memberId, planId, startDate, endDate, suspensions)
        };
        membership.AssignId(id);
        return membership;
    }

    private static int? VisitsLeftOf(Membership membership) =>
        membership is VisitBasedMembership visitBased ? visitBased.VisitsLeft : null;
}
