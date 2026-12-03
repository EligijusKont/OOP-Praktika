using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IMembershipPlanRepository : IRepository<MembershipPlan>
{
    IReadOnlyList<MembershipPlan> GetActive();
    bool HasMemberships(int planId);
    void Update(MembershipPlan plan);
    void Delete(int planId);
}