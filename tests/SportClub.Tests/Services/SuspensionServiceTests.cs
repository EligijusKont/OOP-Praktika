using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class SuspensionServiceTests : ServiceTestBase
{
    [Fact]
    public void Approve_ExtendsMembershipAndBlocksCheckIn()
    {
        var member = RegisterMember();
        var manager = CreateManager();
        BuyOnline(member, CreateTimePlan());
        var suspension = App.Suspensions.Request(member, Clock.Today.AddDays(2), 5, "Liga");

        App.Suspensions.Approve(suspension.Id, manager);

        Assert.Equal(new DateOnly(2027, 1, 4), App.Memberships.GetCurrent(member.Id)!.EndDate);
        Assert.Empty(App.Suspensions.GetPending());
        Clock.AddDays(3);
        Assert.Throws<BusinessRuleException>(() => App.Visits.CheckIn(member.Id, manager));
    }

    [Fact]
    public void Request_MoreThan30Days_Throws()
    {
        var member = RegisterMember();
        BuyOnline(member, CreateTimePlan());

        Assert.Throws<ValidationException>(
            () => App.Suspensions.Request(member, Clock.Today.AddDays(1), 31, null));
    }

    [Fact]
    public void Request_WithoutMembership_Throws()
    {
        var member = RegisterMember();

        Assert.Throws<BusinessRuleException>(
            () => App.Suspensions.Request(member, Clock.Today.AddDays(1), 5, null));
    }
}
