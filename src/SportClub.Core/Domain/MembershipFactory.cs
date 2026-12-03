using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public static class MembershipFactory
{
    public static Membership Create(MembershipPlan plan, int memberId, DateOnly startDate)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (!plan.IsActive)
            throw new BusinessRuleException("Šis planas nebeparduodamas.");

        var endDate = startDate.AddDays(plan.DurationDays - 1);
        return plan.Type switch
        {
            PlanType.TimeBased =>
                new TimeBasedMembership(memberId, plan.Id, startDate, endDate, []),
            PlanType.VisitBased =>
                new VisitBasedMembership(memberId, plan.Id, startDate, endDate, plan.VisitCount!.Value, []),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), "Nežinomas plano tipas.")
        };
    }
}