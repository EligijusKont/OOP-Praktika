using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class VisitServiceTests : ServiceTestBase
{
    [Fact]
    public void CheckIn_VisitBased_DecreasesVisitsLeftInDatabase()
    {
        var member = RegisterMember();
        BuyOnline(member, CreateVisitPlan());

        App.Visits.CheckIn(member.Id, CreateManager());

        var current = Assert.IsType<VisitBasedMembership>(App.Memberships.GetCurrent(member.Id));
        Assert.Equal(9, current.VisitsLeft);
    }

    [Fact]
    public void CheckIn_TwiceSameDay_Throws()
    {
        var member = RegisterMember();
        var manager = CreateManager();
        BuyOnline(member, CreateTimePlan());
        App.Visits.CheckIn(member.Id, manager);

        Assert.Throws<BusinessRuleException>(() => App.Visits.CheckIn(member.Id, manager));
    }

    [Fact]
    public void CheckIn_NextDay_Succeeds()
    {
        var member = RegisterMember();
        var manager = CreateManager();
        BuyOnline(member, CreateTimePlan());
        App.Visits.CheckIn(member.Id, manager);
        Clock.AddDays(1);

        App.Visits.CheckIn(member.Id, manager);

        Assert.Equal(2, App.Visits.GetForMember(member.Id).Count);
    }

    [Fact]
    public void CheckIn_ExpiredMembership_Throws()
    {
        var member = RegisterMember();
        BuyOnline(member, CreateTimePlan());
        Clock.AddDays(30);

        Assert.Throws<BusinessRuleException>(() => App.Visits.CheckIn(member.Id, CreateManager()));
    }
}
