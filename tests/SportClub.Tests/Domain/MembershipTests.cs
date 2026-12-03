using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Domain;

public class MembershipTests
{
    private static readonly DateOnly Start = new(2026, 12, 1);
    private static readonly DateTime Now = new(2026, 12, 1, 10, 0, 0);

    private static MembershipPlan CreatePlan(PlanType type, int planId = 1)
    {
        var plan = type == PlanType.TimeBased
            ? new MembershipPlan("Mėnesio", PlanType.TimeBased, 3000, 30, null)
            : new MembershipPlan("10 apsilankymų", PlanType.VisitBased, 4500, 60, 10);
        plan.AssignId(planId);
        return plan;
    }

    private static Membership CreateMembership(MembershipPlan plan)
    {
        var membership = MembershipFactory.Create(plan, memberId: 1, Start);
        membership.AssignId(1);
        return membership;
    }

    private static Manager CreateManager()
    {
        var manager = new Manager("Ona", "Onaitė", "ona@example.lt", null, "hash", Now);
        manager.AssignId(5);
        return manager;
    }

    [Fact]
    public void Create_TimeBasedPlan_CreatesTimeBasedMembership()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));

        Assert.IsType<TimeBasedMembership>(membership);
        Assert.Equal(new DateOnly(2026, 12, 30), membership.EndDate);
    }

    [Fact]
    public void Create_VisitBasedPlan_SetsVisitsLeft()
    {
        var membership = CreateMembership(CreatePlan(PlanType.VisitBased));

        var visitBased = Assert.IsType<VisitBasedMembership>(membership);
        Assert.Equal(10, visitBased.VisitsLeft);
    }

    [Fact]
    public void Create_InactivePlan_Throws()
    {
        var plan = CreatePlan(PlanType.TimeBased);
        plan.Deactivate();

        Assert.Throws<BusinessRuleException>(() => MembershipFactory.Create(plan, 1, Start));
    }

    [Theory]
    [InlineData(30, MembershipStatus.Active)]
    [InlineData(31, MembershipStatus.Expired)]
    public void GetStatus_DependsOnEndDate(int daysAfterStart, MembershipStatus expected)
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));

        Assert.Equal(expected, membership.GetStatus(Start.AddDays(daysAfterStart - 1)));
    }

    [Fact]
    public void RegisterVisit_VisitBased_DecreasesVisitsLeft()
    {
        var membership = (VisitBasedMembership)CreateMembership(CreatePlan(PlanType.VisitBased));

        membership.RegisterVisit(Start);

        Assert.Equal(9, membership.VisitsLeft);
    }

    [Fact]
    public void RegisterVisit_LastVisit_MakesMembershipExhausted()
    {
        var membership = new VisitBasedMembership(1, 1, Start, Start.AddDays(59), visitsLeft: 1, []);

        membership.RegisterVisit(Start);

        Assert.Equal(MembershipStatus.Exhausted, membership.GetStatus(Start));
        Assert.Throws<BusinessRuleException>(() => membership.RegisterVisit(Start.AddDays(1)));
    }

    [Fact]
    public void RegisterVisit_TimeBased_StaysActive()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));

        membership.RegisterVisit(Start);

        Assert.Equal(MembershipStatus.Active, membership.GetStatus(Start));
    }

    [Fact]
    public void RegisterVisit_Expired_Throws()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));

        Assert.Throws<BusinessRuleException>(() => membership.RegisterVisit(Start.AddDays(30)));
    }

    [Fact]
    public void Extend_TimeBased_AddsDays()
    {
        var plan = CreatePlan(PlanType.TimeBased);
        var membership = CreateMembership(plan);

        membership.Extend(plan, Start);

        Assert.Equal(new DateOnly(2027, 1, 29), membership.EndDate);
    }

    [Fact]
    public void Extend_VisitBased_AddsVisitsAndDays()
    {
        var plan = CreatePlan(PlanType.VisitBased);
        var membership = (VisitBasedMembership)CreateMembership(plan);

        membership.Extend(plan, Start);

        Assert.Equal(20, membership.VisitsLeft);
        Assert.Equal(Start.AddDays(119), membership.EndDate);
    }

    [Fact]
    public void Extend_DifferentPlan_Throws()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased, planId: 1));
        var otherPlan = CreatePlan(PlanType.TimeBased, planId: 2);

        Assert.Throws<BusinessRuleException>(() => membership.Extend(otherPlan, Start));
    }

    [Fact]
    public void Extend_ExpiredMembership_Throws()
    {
        var plan = CreatePlan(PlanType.TimeBased);
        var membership = CreateMembership(plan);

        Assert.Throws<BusinessRuleException>(() => membership.Extend(plan, Start.AddDays(30)));
    }

    [Fact]
    public void ApproveSuspension_ExtendsEndDateAndSuspends()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));
        var suspension = membership.RequestSuspension(new DateOnly(2026, 12, 10), 5, null, Now);
        suspension.AssignId(7);

        membership.ApproveSuspension(7, CreateManager());

        Assert.Equal(new DateOnly(2027, 1, 4), membership.EndDate);
        Assert.Equal(MembershipStatus.Suspended, membership.GetStatus(new DateOnly(2026, 12, 12)));
        Assert.Throws<BusinessRuleException>(() => membership.RegisterVisit(new DateOnly(2026, 12, 12)));
    }

    [Fact]
    public void RejectSuspension_KeepsEndDate()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));
        var suspension = membership.RequestSuspension(new DateOnly(2026, 12, 10), 5, null, Now);
        suspension.AssignId(7);

        membership.RejectSuspension(7, CreateManager());

        Assert.Equal(new DateOnly(2026, 12, 30), membership.EndDate);
        Assert.Equal(MembershipStatus.Active, membership.GetStatus(new DateOnly(2026, 12, 12)));
    }

    [Fact]
    public void RequestSuspension_OverlappingRequest_Throws()
    {
        var membership = CreateMembership(CreatePlan(PlanType.TimeBased));
        membership.RequestSuspension(new DateOnly(2026, 12, 10), 5, null, Now);

        Assert.Throws<BusinessRuleException>(
            () => membership.RequestSuspension(new DateOnly(2026, 12, 8), 3, null, Now));
    }
}