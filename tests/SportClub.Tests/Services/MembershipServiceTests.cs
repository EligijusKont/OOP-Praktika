using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class MembershipServiceTests : ServiceTestBase
{
    [Fact]
    public void Buy_CreatesMembershipAndPayment()
    {
        var member = RegisterMember();

        BuyOnline(member, CreateTimePlan());

        var current = App.Memberships.GetCurrent(member.Id);
        var payment = Assert.Single(App.Memberships.GetPayments(member.Id));
        Assert.NotNull(current);
        Assert.Equal(new DateOnly(2026, 12, 30), current.EndDate);
        Assert.Equal(3000, payment.AmountCents);
        Assert.Equal(PaymentMethod.Online, payment.Method);
    }

    [Fact]
    public void Buy_WhileMembershipOngoing_Throws()
    {
        var member = RegisterMember();
        var plan = CreateTimePlan();
        BuyOnline(member, plan);

        Assert.Throws<BusinessRuleException>(() => BuyOnline(member, plan));
    }

    [Fact]
    public void Buy_AfterMembershipExpired_CreatesNewMembership()
    {
        var member = RegisterMember();
        var plan = CreateTimePlan();
        BuyOnline(member, plan);
        Clock.AddDays(30);

        BuyOnline(member, plan);

        Assert.Equal(2, App.Memberships.GetHistory(member.Id).Count);
    }

    [Fact]
    public void Extend_SamePlan_AddsDaysAndPayment()
    {
        var member = RegisterMember();
        BuyOnline(member, CreateTimePlan());

        App.Memberships.Extend(member, PaymentMethod.Online, null);

        Assert.Equal(new DateOnly(2027, 1, 29), App.Memberships.GetCurrent(member.Id)!.EndDate);
        Assert.Equal(2, App.Memberships.GetPayments(member.Id).Count);
    }

    [Fact]
    public void Buy_Cash_StoresManager()
    {
        var member = RegisterMember();
        var manager = CreateManager();

        App.Memberships.Buy(member, CreateTimePlan().Id, PaymentMethod.Cash, manager);

        var payment = Assert.Single(App.Memberships.GetPayments(member.Id));
        Assert.Equal(manager.Id, payment.ReceivedByManagerId);
    }

    [Fact]
    public void GetExpiringSoon_ReturnsMembershipEndingWithinDays()
    {
        var member = RegisterMember();
        BuyOnline(member, CreateTimePlan());
        Clock.AddDays(25);

        var expiring = App.Memberships.GetExpiringSoon(7);

        Assert.Single(expiring);
    }
}
