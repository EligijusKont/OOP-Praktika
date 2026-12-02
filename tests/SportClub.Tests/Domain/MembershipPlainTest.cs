using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Domain;

public class MembershipPlanTests
{
    [Fact]
    public void Constructor_ValidVisitBasedPlan_SetsProperties()
    {
        var plan = new MembershipPlan("  10 apsilankymų  ", PlanType.VisitBased, 4500, 60, 10);

        Assert.Equal("10 apsilankymų", plan.Name);
        Assert.Equal(PlanType.VisitBased, plan.Type);
        Assert.Equal(4500, plan.PriceCents);
        Assert.Equal(60, plan.DurationDays);
        Assert.Equal(10, plan.VisitCount);
        Assert.True(plan.IsActive);
    }

    [Theory]
    [InlineData(0, 30)]
    [InlineData(-100, 30)]
    [InlineData(3000, 0)]
    public void Constructor_NonPositivePriceOrDuration_Throws(int priceCents, int durationDays)
    {
        Assert.Throws<ValidationException>(
            () => new MembershipPlan("Mėnesio", PlanType.TimeBased, priceCents, durationDays, null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Constructor_VisitBasedWithoutVisits_Throws(int? visitCount)
    {
        Assert.Throws<ValidationException>(
            () => new MembershipPlan("10 apsilankymų", PlanType.VisitBased, 4500, 60, visitCount));
    }

    [Fact]
    public void Constructor_TimeBasedWithVisitCount_Throws()
    {
        Assert.Throws<ValidationException>(
            () => new MembershipPlan("Mėnesio", PlanType.TimeBased, 3000, 30, 10));
    }

    [Fact]
    public void Update_ChangesValuesAndKeepsType()
    {
        var plan = new MembershipPlan("Mėnesio", PlanType.TimeBased, 3000, 30, null);

        plan.Update("Mėnesio+", 3500, 31, null);

        Assert.Equal("Mėnesio+", plan.Name);
        Assert.Equal(3500, plan.PriceCents);
        Assert.Equal(31, plan.DurationDays);
        Assert.Equal(PlanType.TimeBased, plan.Type);
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var plan = new MembershipPlan("Mėnesio", PlanType.TimeBased, 3000, 30, null);

        plan.Deactivate();

        Assert.False(plan.IsActive);
    }
}