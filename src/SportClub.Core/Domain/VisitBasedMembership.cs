namespace SportClub.Core.Domain;

public class VisitBasedMembership : Membership
{
    public int VisitsLeft { get; private set; }

    public VisitBasedMembership(int memberId, int planId, DateOnly startDate, DateOnly endDate,
        int visitsLeft, IEnumerable<Suspension> suspensions)
        : base(memberId, planId, startDate, endDate, suspensions)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(visitsLeft);
        VisitsLeft = visitsLeft;
    }

    protected override bool HasUsageLeft() => VisitsLeft > 0;

    protected override void ConsumeVisit() => VisitsLeft--;

    protected override void AddPlanUsage(MembershipPlan plan) => VisitsLeft += plan.VisitCount!.Value;
}