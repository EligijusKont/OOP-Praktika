using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IMembershipRepository : IRepository<Membership>
{
    Membership? GetLatestForMember(int memberId);
    IReadOnlyList<Membership> GetForMember(int memberId);
    IReadOnlyList<Membership> GetExpiringBetween(DateOnly from, DateOnly to);
    void Update(Membership membership);
}