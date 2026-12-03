using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class PlanServiceTests : ServiceTestBase
{
    [Fact]
    public void Delete_PurchasedPlan_Throws()
    {
        var plan = CreateTimePlan();
        BuyOnline(RegisterMember(), plan);

        Assert.Throws<BusinessRuleException>(() => App.Plans.Delete(plan.Id));
    }

    [Fact]
    public void Delete_UnusedPlan_RemovesIt()
    {
        var plan = CreateTimePlan();

        App.Plans.Delete(plan.Id);

        Assert.Empty(App.Plans.GetAll());
    }

    [Fact]
    public void Deactivate_HidesPlanFromActiveList()
    {
        var plan = CreateTimePlan();

        App.Plans.Deactivate(plan.Id);

        Assert.Empty(App.Plans.GetActive());
        Assert.False(App.Plans.GetById(plan.Id).IsActive);
    }
}
