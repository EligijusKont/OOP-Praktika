using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IVisitRepository : IRepository<Visit>
{
    bool ExistsOn(int membershipId, DateOnly date);
    IReadOnlyList<Visit> GetForMember(int memberId);
}