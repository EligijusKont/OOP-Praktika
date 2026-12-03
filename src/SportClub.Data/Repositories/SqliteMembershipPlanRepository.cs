using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteMembershipPlanRepository : SqliteRepository<MembershipPlan>, IMembershipPlanRepository
{
    public SqliteMembershipPlanRepository(SqliteSession session) : base(session)
    {
    }

    public MembershipPlan? GetById(int id) =>
        QuerySingle("SELECT * FROM MembershipPlans WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<MembershipPlan> GetAll() => Query("SELECT * FROM MembershipPlans ORDER BY Name;");

    public IReadOnlyList<MembershipPlan> GetActive() =>
        Query("SELECT * FROM MembershipPlans WHERE IsActive = 1 ORDER BY Name;");

    public bool HasMemberships(int planId) =>
        Count("SELECT COUNT(*) FROM Memberships WHERE PlanId = @id;", ("@id", planId)) > 0;

    public int Add(MembershipPlan plan) =>
        Insert(plan, """
                     INSERT INTO MembershipPlans (Name, Type, PriceCents, DurationDays, VisitCount, IsActive)
                     VALUES (@name, @type, @price, @days, @visits, @active);
                     """,
            ("@name", plan.Name), ("@type", plan.Type), ("@price", plan.PriceCents),
            ("@days", plan.DurationDays), ("@visits", plan.VisitCount), ("@active", plan.IsActive));

    public void Update(MembershipPlan plan) =>
        Execute("""
                UPDATE MembershipPlans
                SET Name = @name, PriceCents = @price, DurationDays = @days, VisitCount = @visits, IsActive = @active
                WHERE Id = @id;
                """,
            ("@name", plan.Name), ("@price", plan.PriceCents), ("@days", plan.DurationDays),
            ("@visits", plan.VisitCount), ("@active", plan.IsActive), ("@id", plan.Id));

    public void Delete(int planId) => Execute("DELETE FROM MembershipPlans WHERE Id = @id;", ("@id", planId));

    protected override MembershipPlan Map(SqliteDataReader reader)
    {
        var plan = new MembershipPlan(
            reader.ReadText("Name"),
            reader.ReadEnum<PlanType>("Type"),
            reader.ReadInt("PriceCents"),
            reader.ReadInt("DurationDays"),
            reader.ReadIntOrNull("VisitCount"));
        plan.AssignId(reader.ReadInt("Id"));
        if (!reader.ReadBool("IsActive"))
            plan.Deactivate();
        return plan;
    }
}
