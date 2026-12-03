using SportClub.Core.Domain;
using SportClub.Data;

namespace SportClub.Tests.Services;

public abstract class ServiceTestBase : IDisposable
{
    protected const string Password = "slaptazodis1";

    protected FakeClock Clock { get; } = new();
    protected AppServices App { get; }

    protected ServiceTestBase()
    {
        App = new AppServices("Data Source=:memory:", Clock);
    }

    protected Admin LoginAdmin() =>
        (Admin)App.Auth.Login(DatabaseInitializer.AdminEmail, DatabaseInitializer.AdminPassword);

    protected Member RegisterMember(string email = "jonas@example.lt") =>
        App.Auth.Register("Jonas", "Jonaitis", email, null, Password);

    protected Manager CreateManager(string email = "ona@example.lt") =>
        App.Users.CreateManager("Ona", "Onaitė", email, null, Password);

    protected MembershipPlan CreateTimePlan() =>
        App.Plans.Create("Mėnesio", PlanType.TimeBased, 3000, 30, null);

    protected MembershipPlan CreateVisitPlan() =>
        App.Plans.Create("10 apsilankymų", PlanType.VisitBased, 4500, 60, 10);

    protected Membership BuyOnline(Member member, MembershipPlan plan) =>
        App.Memberships.Buy(member, plan.Id, PaymentMethod.Online, null);

    public void Dispose() => App.Dispose();
}
