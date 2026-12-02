using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public class Suspension : Entity
{
    public const int MinDays = 1;
    public const int MaxDays = 30;

    public int MembershipId { get; }
    public DateOnly StartDate { get; }
    public int Days { get; }
    public string? Reason { get; }
    public DateTime RequestedAt { get; }
    public SuspensionStatus Status { get; private set; }
    public int? DecidedByManagerId { get; private set; }

    public DateOnly EndDate => StartDate.AddDays(Days - 1);

    public Suspension(int membershipId, DateOnly startDate, int days, string? reason, DateTime requestedAt)
        : this(membershipId, startDate, days, reason, requestedAt, SuspensionStatus.Pending, null)
    {
    }

    public Suspension(int membershipId, DateOnly startDate, int days, string? reason, DateTime requestedAt,
        SuspensionStatus status, int? decidedByManagerId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(membershipId);
        if (days < MinDays || days > MaxDays)
            throw new ValidationException($"Sustabdymo trukmė turi būti nuo {MinDays} iki {MaxDays} dienų.");
        if (startDate < DateOnly.FromDateTime(requestedAt))
            throw new ValidationException("Sustabdymo pradžia negali būti praeityje.");
        if ((status == SuspensionStatus.Pending) != (decidedByManagerId is null))
            throw new ArgumentException("Išnagrinėtas prašymas turi turėti vadybininką, o laukiantis – ne.");

        MembershipId = membershipId;
        StartDate = startDate;
        Days = days;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        RequestedAt = requestedAt;
        Status = status;
        DecidedByManagerId = decidedByManagerId;
    }

    public bool Covers(DateOnly date) => date >= StartDate && date <= EndDate;

    public void Approve(Manager manager) => Decide(manager, SuspensionStatus.Approved);

    public void Reject(Manager manager) => Decide(manager, SuspensionStatus.Rejected);

    private void Decide(Manager manager, SuspensionStatus decision)
    {
        ArgumentNullException.ThrowIfNull(manager);
        if (Status != SuspensionStatus.Pending)
            throw new BusinessRuleException("Šis prašymas jau išnagrinėtas.");
        Status = decision;
        DecidedByManagerId = manager.Id;
    }
}