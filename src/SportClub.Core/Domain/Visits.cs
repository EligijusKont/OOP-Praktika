namespace SportClub.Core.Domain;

public class Visit : Entity
{
    public int MembershipId { get; }
    public DateTime VisitedAt { get; }
    public int CheckedInByManagerId { get; }

    public Visit(int membershipId, DateTime visitedAt, int checkedInByManagerId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(membershipId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(checkedInByManagerId);
        MembershipId = membershipId;
        VisitedAt = visitedAt;
        CheckedInByManagerId = checkedInByManagerId;
    }
}