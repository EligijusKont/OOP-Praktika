using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public class MembershipPlan : Entity
{
    public string Name { get; private set; }
    public PlanType Type { get; }
    public int PriceCents { get; private set; }
    public int DurationDays { get; private set; }
    public int? VisitCount { get; private set; }
    public bool IsActive { get; private set; }

    public MembershipPlan(string name, PlanType type, int priceCents, int durationDays, int? visitCount)
    {
        Validate(name, type, priceCents, durationDays, visitCount);
        Name = name.Trim();
        Type = type;
        PriceCents = priceCents;
        DurationDays = durationDays;
        VisitCount = visitCount;
        IsActive = true;
    }

    public void Update(string name, int priceCents, int durationDays, int? visitCount)
    {
        Validate(name, Type, priceCents, durationDays, visitCount);
        Name = name.Trim();
        PriceCents = priceCents;
        DurationDays = durationDays;
        VisitCount = visitCount;
    }

    public void Deactivate() => IsActive = false;

    private static void Validate(string name, PlanType type, int priceCents, int durationDays, int? visitCount)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Laukas „Pavadinimas“ privalomas.");
        if (priceCents <= 0)
            throw new ValidationException("Kaina turi būti didesnė už 0.");
        if (durationDays <= 0)
            throw new ValidationException("Trukmė turi būti bent 1 diena.");
        if (type == PlanType.VisitBased && visitCount is null or <= 0)
            throw new ValidationException("Apsilankymų planui reikia nurodyti apsilankymų skaičių.");
        if (type == PlanType.TimeBased && visitCount is not null)
            throw new ValidationException("Laikinis planas neturi apsilankymų skaičiaus.");
    }
}