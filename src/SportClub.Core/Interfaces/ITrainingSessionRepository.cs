using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface ITrainingSessionRepository : IRepository<TrainingSession>
{
    IReadOnlyList<TrainingSession> GetUpcoming(DateTime from);
    void Update(TrainingSession session);
}