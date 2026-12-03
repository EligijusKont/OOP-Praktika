using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Domain;

public class TrainingTests
{
    private static readonly DateTime StartsAt = new(2026, 12, 10, 18, 0, 0);

    private static TrainingSession CreateSession(int capacity = 10) =>
        new("Joga", trainerId: 1, StartsAt, durationMinutes: 60, capacity);

    [Fact]
    public void Trainer_EmptyFirstName_Throws()
    {
        Assert.Throws<ValidationException>(() => new Trainer(" ", "Jonaitis", null));
    }

    [Fact]
    public void Trainer_Deactivate_SetsIsActiveFalse()
    {
        var trainer = new Trainer("Jonas", "Jonaitis", "Joga");

        trainer.Deactivate();

        Assert.False(trainer.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Session_NonPositiveCapacity_Throws(int capacity)
    {
        Assert.Throws<ValidationException>(() => CreateSession(capacity));
    }

    [Fact]
    public void Session_EndsAt_AddsDuration()
    {
        Assert.Equal(new DateTime(2026, 12, 10, 19, 0, 0), CreateSession().EndsAt);
    }

    [Theory]
    [InlineData(17, false)]
    [InlineData(18, true)]
    public void Session_HasStarted_ComparesWithStartTime(int hour, bool expected)
    {
        Assert.Equal(expected, CreateSession().HasStarted(new DateTime(2026, 12, 10, hour, 0, 0)));
    }

    [Fact]
    public void Session_CancelTwice_Throws()
    {
        var session = CreateSession();
        session.Cancel();

        Assert.Throws<BusinessRuleException>(() => session.Cancel());
    }

    [Fact]
    public void Booking_CancelTwice_Throws()
    {
        var booking = new Booking(1, 1, StartsAt.AddDays(-1));
        booking.Cancel();

        Assert.True(booking.IsCancelled);
        Assert.Throws<BusinessRuleException>(() => booking.Cancel());
    }
}