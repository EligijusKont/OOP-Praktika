namespace SportClub.Core.Domain;

public class TimeBasedMembership : Membership
{
    public TimeBasedMembership(int memberId, int planId, DateOnly startDate, DateOnly endDate,
        IEnumerable<Suspension> suspensions)
        : base(memberId, planId, startDate, endDate, suspensions)
    {
    }

    protected override bool HasUsageLeft() => true;

    protected override void ConsumeVisit()
    {
    }

    protected override void AddPlanUsage(MembershipPlan plan)
    {
    }
}