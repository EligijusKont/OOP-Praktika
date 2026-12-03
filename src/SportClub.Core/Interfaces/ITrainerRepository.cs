using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface ITrainerRepository : IRepository<Trainer>
{
    IReadOnlyList<Trainer> GetActive();
    void Update(Trainer trainer);
}