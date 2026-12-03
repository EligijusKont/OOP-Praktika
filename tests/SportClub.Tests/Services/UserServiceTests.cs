using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class UserServiceTests : ServiceTestBase
{
    [Fact]
    public void Block_ManagerBlocksManager_Throws()
    {
        var manager = CreateManager("ona@example.lt");
        var otherManager = CreateManager("petras@example.lt");

        Assert.Throws<BusinessRuleException>(() => App.Users.Block(manager, otherManager.Id));
    }

    [Fact]
    public void Block_Self_Throws()
    {
        var admin = LoginAdmin();

        Assert.Throws<BusinessRuleException>(() => App.Users.Block(admin, admin.Id));
    }

    [Fact]
    public void UpdateContacts_SavesToDatabase()
    {
        var member = RegisterMember();

        App.Users.UpdateContacts(member.Id, "Jonas", "Petraitis", "+37060000000");

        var saved = App.Users.GetById(member.Id);
        Assert.Equal("Petraitis", saved.LastName);
        Assert.Equal("+37060000000", saved.Phone);
    }
}
