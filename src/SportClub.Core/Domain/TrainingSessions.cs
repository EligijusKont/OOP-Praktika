using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public class TrainingSession : Entity
{
    public string Title { get; }
    public int TrainerId { get; }
    public DateTime StartsAt { get; }
    public int DurationMinutes { get; }
    public int Capacity { get; }
    public bool IsCancelled { get; private set; }

    public DateTime EndsAt => StartsAt.AddMinutes(DurationMinutes);

    public TrainingSession(string title, int trainerId, DateTime startsAt, int durationMinutes, int capacity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ValidationException("Laukas „Pavadinimas“ privalomas.");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trainerId);
        if (durationMinutes <= 0)
            throw new ValidationException("Trukmė turi būti didesnė už 0 minučių.");
        if (capacity <= 0)
            throw new ValidationException("Vietų skaičius turi būti didesnis už 0.");

        Title = title.Trim();
        TrainerId = trainerId;
        StartsAt = startsAt;
        DurationMinutes = durationMinutes;
        Capacity = capacity;
    }

    public bool HasStarted(DateTime now) => now >= StartsAt;

    public void Cancel()
    {
        if (IsCancelled)
            throw new BusinessRuleException("Treniruotė jau atšaukta.");
        IsCancelled = true;
    }
}