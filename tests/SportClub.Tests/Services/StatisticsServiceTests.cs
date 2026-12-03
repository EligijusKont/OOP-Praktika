namespace SportClub.Tests.Services;

public class StatisticsServiceTests : ServiceTestBase
{
    [Fact]
    public void Statistics_CountRevenueMembersAndPopularPlans()
    {
        var timePlan = CreateTimePlan();
        BuyOnline(RegisterMember("jonas@example.lt"), timePlan);
        BuyOnline(RegisterMember("petras@example.lt"), timePlan);
        BuyOnline(RegisterMember("ona.n@example.lt"), CreateVisitPlan());

        Assert.Equal(10500, App.Statistics.GetRevenueCents(Clock.Today, Clock.Today));
        Assert.Equal(3, App.Statistics.GetActiveMemberCount());
        var top = App.Statistics.GetPopularPlans(1);
        Assert.Equal("Mėnesio", Assert.Single(top).Name);
        Assert.Equal(2, top[0].Count);
    }
}
