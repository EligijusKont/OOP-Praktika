using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface ISuspensionRepository : IRepository<Suspension>
{
    IReadOnlyList<Suspension> GetPending();
    void Update(Suspension suspension);
}