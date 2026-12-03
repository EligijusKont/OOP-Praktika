using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Services;

public class TrainingServiceTests : ServiceTestBase
{
    private TrainingSession CreateSession(int capacity = 10)
    {
        var trainer = App.Trainers.Add("Rasa", "Rasaitė", "Joga");
        return App.Trainings.CreateSession("Joga", trainer.Id, Clock.Now.AddDays(2), 60, capacity);
    }

    private Member MemberWithMembership(string email = "jonas@example.lt")
    {
        var member = RegisterMember(email);
        BuyOnline(member, CreateTimePlan());
        return member;
    }

    [Fact]
    public void Book_ValidMembership_AddsParticipant()
    {
        var session = CreateSession();
        var member = MemberWithMembership();

        App.Trainings.Book(member, session.Id);

        Assert.Equal(member.Id, Assert.Single(App.Trainings.GetParticipants(session.Id)).Id);
        Assert.Equal(9, App.Trainings.GetFreeSpots(session));
    }

    [Fact]
    public void Book_NoFreeSpots_Throws()
    {
        var session = CreateSession(capacity: 1);
        App.Trainings.Book(MemberWithMembership("jonas@example.lt"), session.Id);

        Assert.Throws<BusinessRuleException>(
            () => App.Trainings.Book(MemberWithMembership("petras@example.lt"), session.Id));
    }

    [Fact]
    public void Book_Twice_Throws()
    {
        var session = CreateSession();
        var member = MemberWithMembership();
        App.Trainings.Book(member, session.Id);

        Assert.Throws<BusinessRuleException>(() => App.Trainings.Book(member, session.Id));
    }

    [Fact]
    public void Book_WithoutMembership_Throws()
    {
        var session = CreateSession();

        Assert.Throws<BusinessRuleException>(() => App.Trainings.Book(RegisterMember(), session.Id));
    }

    [Fact]
    public void CancelBooking_AfterStart_Throws()
    {
        var session = CreateSession();
        var member = MemberWithMembership();
        var booking = App.Trainings.Book(member, session.Id);
        Clock.AddDays(3);

        Assert.Throws<BusinessRuleException>(() => App.Trainings.CancelBooking(member, booking.Id));
    }

    [Fact]
    public void CancelSession_CancelsAllBookings()
    {
        var session = CreateSession();
        var member = MemberWithMembership();
        App.Trainings.Book(member, session.Id);

        App.Trainings.CancelSession(session.Id);

        Assert.Empty(App.Trainings.GetParticipants(session.Id));
        Assert.All(App.Trainings.GetMemberBookings(member.Id), b => Assert.True(b.IsCancelled));
        Assert.Empty(App.Trainings.GetSchedule());
    }
}
