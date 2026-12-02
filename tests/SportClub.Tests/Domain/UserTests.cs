using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Domain;

public class UserTests
{
    private static readonly DateTime Created = new(2026, 12, 1, 10, 0, 0);

    private static Member CreateMember(string firstName = "Jonas", string lastName = "Jonaitis",
                                       string email = "jonas@example.lt", string? phone = null)
        => new(firstName, lastName, email, phone, "hash", Created);

    [Fact]
    public void Constructor_NormalizesEmailAndTrimsNames()
    {
        var member = CreateMember(firstName: " Jonas ", email: " Jonas@Example.LT ");

        Assert.Equal("Jonas", member.FirstName);
        Assert.Equal("jonas@example.lt", member.Email);
        Assert.Equal("Jonas Jonaitis", member.FullName);
    }

    [Fact]
    public void Constructor_EmptyFirstName_Throws()
    {
        Assert.Throws<ValidationException>(() => CreateMember(firstName: "   "));
    }

    [Theory]
    [InlineData("")]
    [InlineData("jonas")]
    [InlineData("jonas@")]
    [InlineData("Jonas <jonas@example.lt>")]
    public void Constructor_InvalidEmail_Throws(string email)
    {
        Assert.Throws<ValidationException>(() => CreateMember(email: email));
    }

    [Fact]
    public void UpdateContacts_EmptyPhone_SetsNull()
    {
        var member = CreateMember(phone: "+37060000000");

        member.UpdateContacts("Petras", "Petraitis", "  ");

        Assert.Equal("Petras Petraitis", member.FullName);
        Assert.Null(member.Phone);
    }

    [Fact]
    public void Role_DependsOnSubclass()
    {
        User admin = new Admin("Ona", "Onaitė", "ona@example.lt", null, "hash", Created);
        User manager = new Manager("Rasa", "Rasaitė", "rasa@example.lt", null, "hash", Created);
        User member = CreateMember();

        Assert.Equal(UserRole.Admin, admin.Role);
        Assert.Equal(UserRole.Manager, manager.Role);
        Assert.Equal(UserRole.Member, member.Role);
    }

    [Fact]
    public void Block_ThenUnblock_ChangesIsBlocked()
    {
        var member = CreateMember();

        member.Block();
        Assert.True(member.IsBlocked);

        member.Unblock();
        Assert.False(member.IsBlocked);
    }
}