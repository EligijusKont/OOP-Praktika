using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class AuthServiceTests : ServiceTestBase
{
    [Fact]
    public void Login_SeededAdmin_ReturnsAdmin()
    {
        var user = LoginAdmin();

        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Fact]
    public void Login_CorrectPassword_ReturnsMember()
    {
        RegisterMember();

        var user = App.Auth.Login(" JONAS@example.lt ", Password);

        Assert.IsType<Member>(user);
    }

    [Fact]
    public void Register_DuplicateEmail_Throws()
    {
        RegisterMember("jonas@example.lt");

        Assert.Throws<BusinessRuleException>(() => RegisterMember("JONAS@example.lt"));
    }

    [Fact]
    public void Register_ShortPassword_Throws()
    {
        Assert.Throws<ValidationException>(
            () => App.Auth.Register("Jonas", "Jonaitis", "jonas@example.lt", null, "trumpas"));
    }

    [Fact]
    public void Login_WrongPassword_Throws()
    {
        RegisterMember();

        Assert.Throws<LoginFailedException>(() => App.Auth.Login("jonas@example.lt", "neteisingas1"));
    }

    [Fact]
    public void Login_BlockedUser_Throws()
    {
        var member = RegisterMember();
        App.Users.Block(LoginAdmin(), member.Id);

        Assert.Throws<LoginFailedException>(() => App.Auth.Login("jonas@example.lt", Password));
    }
}
