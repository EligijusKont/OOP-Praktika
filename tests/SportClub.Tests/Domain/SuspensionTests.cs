using SportClub.Core.Domain;
using SportClub.Core.Exceptions;

namespace SportClub.Tests.Domain;

public class SuspensionTests
{
    private static readonly DateTime RequestedAt = new(2026, 12, 1, 10, 0, 0);
    private static readonly DateOnly Start = new(2026, 12, 10);

    private static Suspension CreateSuspension(int days = 3) =>
        new(membershipId: 1, Start, days, "Liga", RequestedAt);

    private static Manager CreateManager(int id)
    {
        var manager = new Manager("Ona", "Onaitė", "ona@example.lt", null, "hash", RequestedAt);
        manager.AssignId(id);
        return manager;
    }

    [Fact]
    public void Constructor_NewRequest_IsPending()
    {
        var suspension = CreateSuspension();

        Assert.Equal(SuspensionStatus.Pending, suspension.Status);
        Assert.Null(suspension.DecidedByManagerId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void Constructor_DaysOutOfRange_Throws(int days)
    {
        Assert.Throws<ValidationException>(() => CreateSuspension(days));
    }

    [Fact]
    public void Constructor_StartDateInPast_Throws()
    {
        var yesterday = new DateOnly(2026, 11, 30);

        Assert.Throws<ValidationException>(
            () => new Suspension(1, yesterday, 3, null, RequestedAt));
    }

    [Fact]
    public void EndDate_IsLastSuspendedDay()
    {
        var suspension = CreateSuspension(days: 3);

        Assert.Equal(new DateOnly(2026, 12, 12), suspension.EndDate);
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(12, true)]
    [InlineData(13, false)]
    public void Covers_ReturnsTrueOnlyInsidePeriod(int day, bool expected)
    {
        var suspension = CreateSuspension(days: 3);

        Assert.Equal(expected, suspension.Covers(new DateOnly(2026, 12, day)));
    }

    [Fact]
    public void Approve_SetsStatusAndManager()
    {
        var suspension = CreateSuspension();

        suspension.Approve(CreateManager(id: 5));

        Assert.Equal(SuspensionStatus.Approved, suspension.Status);
        Assert.Equal(5, suspension.DecidedByManagerId);
    }

    [Fact]
    public void Reject_SetsStatusRejected()
    {
        var suspension = CreateSuspension();

        suspension.Reject(CreateManager(id: 5));

        Assert.Equal(SuspensionStatus.Rejected, suspension.Status);
    }

    [Fact]
    public void Approve_AlreadyDecided_Throws()
    {
        var suspension = CreateSuspension();
        suspension.Reject(CreateManager(id: 5));

        Assert.Throws<BusinessRuleException>(() => suspension.Approve(CreateManager(id: 6)));
    }
}