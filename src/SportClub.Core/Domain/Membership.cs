using SportClub.Core.Exceptions;

namespace SportClub.Core.Domain;

public abstract class Membership : Entity
{
    private readonly List<Suspension> _suspensions;

    public int MemberId { get; }
    public int PlanId { get; }
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; private set; }
    public IReadOnlyList<Suspension> Suspensions => _suspensions;

    protected Membership(int memberId, int planId, DateOnly startDate, DateOnly endDate,
        IEnumerable<Suspension> suspensions)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(memberId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(planId);
        if (endDate < startDate)
            throw new ArgumentException("Pabaigos data negali būti ankstesnė už pradžios datą.");

        MemberId = memberId;
        PlanId = planId;
        StartDate = startDate;
        EndDate = endDate;
        _suspensions = suspensions.ToList();
    }

    // Template Method: bendras algoritmas, vieną žingsnį (HasUsageLeft) sprendžia vaikinė klasė.
    public MembershipStatus GetStatus(DateOnly date)
    {
        if (date > EndDate)
            return MembershipStatus.Expired;
        if (IsSuspendedOn(date))
            return MembershipStatus.Suspended;
        if (!HasUsageLeft())
            return MembershipStatus.Exhausted;
        return MembershipStatus.Active;
    }

    public bool IsValidOn(DateOnly date) => GetStatus(date) == MembershipStatus.Active;

    public bool IsOngoingOn(DateOnly date) =>
        GetStatus(date) is MembershipStatus.Active or MembershipStatus.Suspended;

    public void RegisterVisit(DateOnly date)
    {
        var status = GetStatus(date);
        if (status != MembershipStatus.Active)
            throw new BusinessRuleException(status switch
            {
                MembershipStatus.Expired => "Narystė pasibaigusi.",
                MembershipStatus.Suspended => "Narystė sustabdyta.",
                MembershipStatus.Exhausted => "Visi apsilankymai išnaudoti.",
                _ => "Narystė negalioja."
            });
        ConsumeVisit();
    }

    public void Extend(MembershipPlan plan, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (plan.Id != PlanId)
            throw new BusinessRuleException("Pratęsti galima tik tuo pačiu planu.");
        if (!plan.IsActive)
            throw new BusinessRuleException("Šis planas nebeparduodamas.");
        if (!IsOngoingOn(today))
            throw new BusinessRuleException("Narystė jau pasibaigė – pirkite naują.");

        EndDate = EndDate.AddDays(plan.DurationDays);
        AddPlanUsage(plan);
    }

    public Suspension RequestSuspension(DateOnly startDate, int days, string? reason, DateTime requestedAt)
    {
        var suspension = new Suspension(Id, startDate, days, reason, requestedAt);
        if (startDate > EndDate)
            throw new BusinessRuleException("Sustabdymas turi prasidėti, kol narystė dar galioja.");
        if (_suspensions.Any(s => s.Status != SuspensionStatus.Rejected
                                  && (s.Covers(suspension.StartDate) || suspension.Covers(s.StartDate))))
            throw new BusinessRuleException("Šiam laikotarpiui jau yra sustabdymas arba laukiantis prašymas.");

        _suspensions.Add(suspension);
        return suspension;
    }

    public void ApproveSuspension(int suspensionId, Manager manager)
    {
        var suspension = FindSuspension(suspensionId);
        suspension.Approve(manager);
        EndDate = EndDate.AddDays(suspension.Days);
    }

    public void RejectSuspension(int suspensionId, Manager manager) =>
        FindSuspension(suspensionId).Reject(manager);

    protected abstract bool HasUsageLeft();
    protected abstract void ConsumeVisit();
    protected abstract void AddPlanUsage(MembershipPlan plan);

    private bool IsSuspendedOn(DateOnly date) =>
        _suspensions.Any(s => s.Status == SuspensionStatus.Approved && s.Covers(date));

    private Suspension FindSuspension(int suspensionId) =>
        _suspensions.FirstOrDefault(s => s.Id == suspensionId)
        ?? throw new NotFoundException("Sustabdymo prašymas nerastas.");
}