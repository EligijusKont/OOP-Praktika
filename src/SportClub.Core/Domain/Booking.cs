using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public class Booking : Entity
{
    public int TrainingSessionId { get; }
    public int MemberId { get; }
    public DateTime BookedAt { get; }
    public bool IsCancelled { get; private set; }

    public Booking(int trainingSessionId, int memberId, DateTime bookedAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trainingSessionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(memberId);
        TrainingSessionId = trainingSessionId;
        MemberId = memberId;
        BookedAt = bookedAt;
    }

    public void Cancel()
    {
        if (IsCancelled)
            throw new BusinessRuleException("Registracija jau atšaukta.");
        IsCancelled = true;
    }
}